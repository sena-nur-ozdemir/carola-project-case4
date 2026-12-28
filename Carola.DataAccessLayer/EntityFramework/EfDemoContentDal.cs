using System.Data;
using Carola.DataAccessLayer.Abstract;
using Carola.DataAccessLayer.Context;
using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace Carola.DataAccessLayer.EntityFramework;

public class EfDemoContentDal : IDemoContentDal
{
    private readonly CarolaContext _db;
    private const string Fleet = "/carola-demo/fleet/";
    private const string Places = "/carola-demo/branches/";
    private const string Hero = "/carola-demo/hero/";
    private static readonly (string Title, string Description, string Photo)[] PortfolioSlides =
    [
        ("Luxury Without Limits", "Experience premium comfort and effortless travel with our rental fleet.", "luxury.webp"),
        ("Discover a New Level of Comfort", "From daily commutes to city escapes, find a car that fits your plans.", "city.webp"),
        ("Drive Beyond Expectations", "Make room for adventure with a vehicle ready for the road ahead.", "adventure.webp")
    ];
    private static readonly (string Name, string Photo)[] PortfolioCategories =
    [
        ("Luxury Sedan", "bmw-320i.jpg"), ("Sedan", "toyota-corolla.jpg"),
        ("SUV", "toyota-rav4.jpg"), ("Sport", "bmw-420i.jpg"),
        ("Hatchback", "fiat-500.jpg"), ("Truck", "toyota-hilux.jpg")
    ];
    public EfDemoContentDal(CarolaContext db) => _db = db;

    private static string NormalizeName(string name) => name.Trim().Replace('İ', 'I').Replace('ı', 'i');
    private static bool Same(string a, string b) =>
        string.Equals(NormalizeName(a), NormalizeName(b), StringComparison.OrdinalIgnoreCase);

    internal sealed record DemoCarKey(string Plate, string Brand, string Model);

    // Örnek veri ve görsel ekleme işlemleri aynı kilidi kullanır.
    private Task LockDemoAsync(CancellationToken ct) => _db.Database.ExecuteSqlRawAsync("""
        DECLARE @result int;
        EXEC @result = sys.sp_getapplock @Resource = N'Carola.DemoContent',
            @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;
        IF @result < 0 THROW 51000, 'Demo content is busy.', 1;
        """, ct);

    public async Task<PortfolioImageResult> ApplyPortfolioImagesAsync(CancellationToken cancellationToken = default)
    {
        var ct = cancellationToken;
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        await LockDemoAsync(ct);
        var slides = await _db.Sliders.Where(x => x.IsActive).OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.SliderId).ToListAsync(ct);
        var categories = await _db.Categories.Where(x => x.IsActive).OrderBy(x => x.CategoryId).ToListAsync(ct);
        var result = FillBlankImages(slides, categories);
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return result;
    }

    internal static PortfolioImageResult FillBlankImages(List<Slider> slides, List<Category> categories)
    {
        int updatedSlides = 0, updatedCategories = 0;
        foreach (var design in PortfolioSlides)
        {
            var matches = slides.Where(x => x.IsActive && Same(x.Title, design.Title)).ToList();
            if (matches.Count == 1 && string.IsNullOrWhiteSpace(matches[0].ImageUrl))
            {
                matches[0].ImageUrl = Hero + design.Photo;
                updatedSlides++;
            }
        }
        foreach (var design in PortfolioCategories)
        {
            var matches = categories.Where(x => x.IsActive && Same(x.CategoryName, design.Name)).ToList();
            if (matches.Count == 1 && string.IsNullOrWhiteSpace(matches[0].ImageUrl))
            {
                matches[0].ImageUrl = Fleet + design.Photo;
                updatedCategories++;
            }
        }
        return new PortfolioImageResult(updatedSlides, updatedCategories);
    }

    public async Task<DemoContentResult> AddMissingAsync(CancellationToken cancellationToken = default)
    {
        var ct = cancellationToken;
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        await LockDemoAsync(ct);
        var brands = await _db.Brands.OrderBy(x => x.BrandId).ToListAsync(ct);
        var categories = await _db.Categories.OrderBy(x => x.CategoryId).ToListAsync(ct);
        var locations = await _db.Locations.OrderBy(x => x.LocationId).ToListAsync(ct);
        var branches = await _db.Branches.Include(x => x.Location).OrderBy(x => x.BranchId).ToListAsync(ct);
        var cars = await _db.Cars.Select(x => new DemoCarKey(x.PlateNumber, x.Brand.BrandName, x.Model)).ToListAsync(ct);
        var result = StageMissing(brands, categories, locations, branches, cars,
            await _db.Sliders.AnyAsync(ct), await _db.WhyChooseUsItems.AnyAsync(ct));
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return result;
    }

    // Pasif kayıtlar ve görseli boş bırakılan araçlar da korunur.
    internal DemoContentResult StageMissing(List<Brand> brands, List<Category> categories,
        List<Location> locations, List<Branch> branches, List<DemoCarKey> cars,
        bool hasSlides, bool hasBenefits)
    {
        var plates = cars.Select(x => string.Concat(x.Plate.Where(c => !char.IsWhiteSpace(c))))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        int addedCars = 0, addedBrands = 0, addedCategories = 0, addedLocations = 0,
            addedBranches = 0, addedSliders = 0, addedBenefits = 0;

        Brand BrandFor(string name, string country)
        {
            var match = brands.Where(b => Same(b.BrandName, name)).OrderByDescending(b => b.IsActive).FirstOrDefault();
            if (match != null) return match;
            var brand = new Brand
            {
                BrandName = name, Country = country, IsActive = true, IsFeatured = true,
                LogoUrl = $"/carola-demo/brands/{name.ToLowerInvariant()}.png"
            };
            brands.Add(brand); _db.Brands.Add(brand); addedBrands++;
            return brand;
        }

        Category CategoryFor(string name, string image)
        {
            var match = categories.Where(c => Same(c.CategoryName, name)).OrderByDescending(c => c.IsActive).FirstOrDefault();
            if (match != null) return match;
            var category = new Category { CategoryName = name, ImageUrl = image, IsActive = true };
            categories.Add(category); _db.Categories.Add(category); addedCategories++;
            return category;
        }

        Branch? BranchFor(string name, string city, string image, bool airport)
        {
            var match = branches.Where(b => Same(b.BranchName, name) && Same(b.Location.City, city))
                .OrderByDescending(b => b.IsActive && b.Location.IsActive).FirstOrDefault();
            if (match != null) return match;
            var location = locations.Where(l => Same(l.City, city) && Same(l.LocationName, city))
                .OrderByDescending(l => l.IsActive).FirstOrDefault();
            if (location is { IsActive: false }) return null;
            location ??= locations.FirstOrDefault(l => Same(l.City, city) && l.IsActive);
            if (location == null)
            {
                location = new Location { City = city, LocationName = city, IsActive = true };
                locations.Add(location); _db.Locations.Add(location); addedLocations++;
            }
            var branch = new Branch
            {
                BranchName = name,
                Location = location,
                Address = city + " — Demo location",
                ImageUrl = image,
                IsAirportBranch = airport,
                IsFeatured = true,
                IsActive = true
            };
            branches.Add(branch); _db.Branches.Add(branch); addedBranches++;
            return branch;
        }

        var bmw = BrandFor("BMW", "Germany");
        var fiat = BrandFor("Fiat", "Italy");
        var toyota = BrandFor("Toyota", "Japan");
        var luxury = CategoryFor("Luxury Sedan", Fleet + "bmw-320i.jpg");
        var sedan = CategoryFor("Sedan", Fleet + "toyota-corolla.jpg");
        var suv = CategoryFor("SUV", Fleet + "toyota-rav4.jpg");
        var sport = CategoryFor("Sport", Fleet + "bmw-420i.jpg");
        var hatchback = CategoryFor("Hatchback", Fleet + "fiat-500.jpg");
        var truck = CategoryFor("Truck", Fleet + "toyota-hilux.jpg");

        var esenboga = BranchFor("Esenboğa Havalimanı", "Ankara", Places + "ankara.jpg", true);
        var antalya = BranchFor("Antalya Havalimanı", "Antalya", Places + "antalya.jpg", true);
        var istanbul = BranchFor("İstanbul Havalimanı", "İstanbul", Places + "istanbul.jpg", true);
        var kadikoy = BranchFor("Kadıköy Merkez", "İstanbul", Places + "kadikoy.jpg", false);
        var sabiha = BranchFor("Sabiha Gökçen Havalimanı", "İstanbul", Places + "sabiha.jpg", true);
        var izmir = BranchFor("Adnan Menderes Havalimanı", "İzmir", Places + "izmir.jpg", true);

        void CarFor(Brand brand, Category category, Branch? branch, string model, string suffix,
            decimal price, int year, int seats, int luggage, int km, string fuel, string gear, string photo)
        {
            var plate = "DEMO-" + suffix;
            if (branch == null || !brand.IsActive || !category.IsActive || !branch.IsActive || !branch.Location.IsActive) return;
            if (cars.Any(x => Same(x.Brand, brand.BrandName) && Same(x.Model, model)) || !plates.Add(plate)) return;
            var car = new Car
            {
                Brand = brand,
                Category = category,
                Branch = branch,
                Model = model,
                PlateNumber = plate,
                DailyPrice = price,
                ModelYear = year,
                SeatCount = seats,
                LuggageCapacity = luggage,
                Mileage = km,
                FuelType = fuel,
                TransmissionType = gear,
                ImageUrl = Fleet + photo,
                IsActive = true,
                IsUnderMaintenance = false
            };
            _db.Cars.Add(car); addedCars++;
        }

        CarFor(bmw, luxury, kadikoy, "320i", "BMW320", 2600m, 2024, 5, 480, 15000, "Benzin", "Otomatik", "bmw-320i.jpg");
        CarFor(fiat, sedan, esenboga, "Egea", "EGEA", 1250m, 2024, 5, 520, 26000, "Benzin", "Manuel", "fiat-egea.jpg");
        CarFor(toyota, sedan, antalya, "Corolla", "COROLLA", 1650m, 2024, 5, 471, 21000, "Hibrit", "Otomatik", "toyota-corolla.jpg");
        CarFor(toyota, suv, istanbul, "RAV4", "RAV4", 2850m, 2024, 5, 580, 18000, "Hibrit", "Otomatik", "toyota-rav4.jpg");
        CarFor(bmw, suv, sabiha, "X3", "BMWX3", 3350m, 2024, 5, 550, 13000, "Benzin", "Otomatik", "bmw-x3.jpg");
        CarFor(fiat, hatchback, izmir, "500", "FIAT500", 1050m, 2023, 4, 185, 22000, "Benzin", "Manuel", "fiat-500.jpg");
        CarFor(toyota, suv, kadikoy, "C-HR", "CHR", 2250m, 2024, 5, 388, 11000, "Hibrit", "Otomatik", "toyota-chr.jpg");
        CarFor(bmw, sport, istanbul, "420i", "BMW420", 3200m, 2024, 4, 440, 12000, "Benzin", "Otomatik", "bmw-420i.jpg");
        CarFor(toyota, truck, esenboga, "Hilux", "HILUX", 2900m, 2024, 5, 600, 24000, "Dizel", "Otomatik", "toyota-hilux.jpg");

        if (!hasSlides)
        {
            for (int i = 0; i < PortfolioSlides.Length; i++)
            {
                var design = PortfolioSlides[i];
                _db.Sliders.Add(new Slider
                {
                    Title = design.Title,
                    Description = design.Description,
                    ImageUrl = Hero + design.Photo,
                    ButtonText = "Explore Cars",
                    ButtonUrl = "/Cars",
                    DisplayOrder = i + 1,
                    IsActive = true
                });
                addedSliders++;
            }
        }
        if (!hasBenefits)
        {
            string[] titles = ["Best Price Guarantee", "24/7 Customer Support", "Wide Range of Vehicles", "Easy and Fast Booking"];
            string[] descriptions = ["Find a rental that fits your budget.", "Our team is here to help with your rental.", "Choose from a wide range of comfortable vehicles.", "Select your vehicle and request a booking in a few steps."];
            string[] icons = ["fas fa-wallet", "fas fa-headset", "fas fa-car", "fas fa-calendar-check"];
            for (int i = 0; i < titles.Length; i++)
                _db.WhyChooseUsItems.Add(new WhyChooseUs
                {
                    Title = titles[i],
                    Description = descriptions[i],
                    IconClass = icons[i],
                    DisplayOrder = i + 1,
                    IsActive = true
                });
            addedBenefits = titles.Length;
        }
        return new DemoContentResult(addedCars, addedBrands, addedCategories, addedLocations,
            addedBranches, addedSliders, addedBenefits);
    }
}
