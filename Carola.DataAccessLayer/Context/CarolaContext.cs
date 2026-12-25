
using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Enums;
using Microsoft.EntityFrameworkCore;

namespace Carola.DataAccessLayer.Context
{
    public class CarolaContext : DbContext
    {
        public CarolaContext(DbContextOptions<CarolaContext> options)
            : base(options)
        {
        }

        // Araç ve marka yönetimi
        public DbSet<Brand> Brands => Set<Brand>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Car> Cars => Set<Car>();
        public DbSet<CarImage> CarImages => Set<CarImage>();
        public DbSet<CarReview> CarReviews => Set<CarReview>();

        // Şube ve lokasyon yönetimi
        public DbSet<Location> Locations => Set<Location>();
        public DbSet<Branch> Branches => Set<Branch>();

        // Müşteri ve rezervasyon
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Reservation> Reservations => Set<Reservation>();

        // Ana sayfa ve genel içerikler
        public DbSet<Slider> Sliders => Set<Slider>();
        public DbSet<WhyChooseUs> WhyChooseUsItems => Set<WhyChooseUs>();
        public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();

        // Kampanya
        public DbSet<Coupon> Coupons => Set<Coupon>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // BRAND
            modelBuilder.Entity<Brand>()
                .Property(x => x.BrandName)
                .HasMaxLength(100);

            modelBuilder.Entity<Brand>()
                .HasIndex(x => x.BrandName)
                .IsUnique();

            // CAR
            modelBuilder.Entity<Car>()
                .Property(x => x.PlateNumber)
                .HasMaxLength(20);

            modelBuilder.Entity<Car>()
                .HasIndex(x => x.PlateNumber)
                .IsUnique();

            modelBuilder.Entity<Car>()
                .Property(x => x.DailyPrice)
                .HasPrecision(12, 2);

            // RESERVATION PRICE
            modelBuilder.Entity<Reservation>()
                .Property(x => x.DailyPriceSnapshot)
                .HasPrecision(12, 2);

            modelBuilder.Entity<Reservation>()
                .Property(x => x.TotalPrice)
                .HasPrecision(12, 2);

            modelBuilder.Entity<Reservation>()
                .Property(x => x.DiscountAmount)
                .HasPrecision(12, 2);

            modelBuilder.Entity<Reservation>()
                .HasOne(x => x.AppliedCoupon)
                .WithMany()
                .HasForeignKey(x => x.AppliedCouponId)
                .OnDelete(DeleteBehavior.Restrict);

            // Pending, Approved and Completed hold the code. Keep cancelled/rejected history.
            modelBuilder.Entity<Reservation>()
                .HasIndex(x => x.AppliedCouponId)
                .IsUnique()
                .HasFilter($"[AppliedCouponId] IS NOT NULL AND [Status] IN ({(int)ReservationStatus.Pending}, " +
                    $"{(int)ReservationStatus.Approved}, {(int)ReservationStatus.Completed})");

            modelBuilder.Entity<Reservation>()
                .ToTable(t => t.HasCheckConstraint("CK_Reservations_CouponDiscount",
                    "([AppliedCouponId] IS NULL AND [DiscountAmount] IS NULL) OR " +
                    "([AppliedCouponId] IS NOT NULL AND [DiscountAmount] IS NOT NULL " +
                    "AND [DiscountAmount] > 0 AND [TotalPrice] >= 0)"));

            // LOCATION -> BRANCH
            modelBuilder.Entity<Branch>()
                .HasOne(x => x.Location)
                .WithMany(x => x.Branches)
                .HasForeignKey(x => x.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            // BRAND -> CAR
            modelBuilder.Entity<Car>()
                .HasOne(x => x.Brand)
                .WithMany(x => x.Cars)
                .HasForeignKey(x => x.BrandId)
                .OnDelete(DeleteBehavior.Restrict);

            // CATEGORY -> CAR
            modelBuilder.Entity<Car>()
                .HasOne(x => x.Category)
                .WithMany(x => x.Cars)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // BRANCH -> CAR
            modelBuilder.Entity<Car>()
                .HasOne(x => x.Branch)
                .WithMany(x => x.Cars)
                .HasForeignKey(x => x.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            // CUSTOMER -> RESERVATION
            modelBuilder.Entity<Reservation>()
                .HasOne(x => x.Customer)
                .WithMany(x => x.Reservations)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // CAR -> RESERVATION
            modelBuilder.Entity<Reservation>()
                .HasOne(x => x.Car)
                .WithMany()
                .HasForeignKey(x => x.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            // PICKUP BRANCH -> RESERVATION
            modelBuilder.Entity<Reservation>()
                .HasOne(x => x.PickupBranch)
                .WithMany()
                .HasForeignKey(x => x.PickupBranchId)
                .OnDelete(DeleteBehavior.Restrict);

            // RETURN BRANCH -> RESERVATION
            modelBuilder.Entity<Reservation>()
                .HasOne(x => x.ReturnBranch)
                .WithMany()
                .HasForeignKey(x => x.ReturnBranchId)
                .OnDelete(DeleteBehavior.Restrict);

            // RESERVATION DATE SEARCH
            modelBuilder.Entity<Reservation>()
                .HasIndex(x => new
                {
                    x.CarId,
                    x.PickupDate,
                    x.ReturnDate
                });

            // CAR -> IMAGES
            modelBuilder.Entity<CarImage>()
                .HasOne(x => x.Car)
                .WithMany()
                .HasForeignKey(x => x.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CarImage>()
                .Property(x => x.ImageUrl)
                .HasMaxLength(500);

            // CAR -> REVIEWS
            modelBuilder.Entity<CarReview>()
                .HasOne(x => x.Car)
                .WithMany()
                .HasForeignKey(x => x.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CarReview>()
                .Property(x => x.Comment)
                .HasMaxLength(1000);

            modelBuilder.Entity<CarReview>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_CarReviews_Rating",
                    "[Rating] BETWEEN 1 AND 5"));

            // One coupon per approved reservation; older records have no coupon.
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.OfferCoupon)
                .WithOne()
                .HasForeignKey<Reservation>(r => r.OfferCouponId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .Property(r => r.OfferEmailError)
                .HasMaxLength(250);

            // COUPON
            modelBuilder.Entity<Coupon>()
                .Property(x => x.Code)
                .HasMaxLength(50);

            modelBuilder.Entity<Coupon>()
                .HasIndex(x => x.Code)
                .IsUnique();

            modelBuilder.Entity<Coupon>()
                .Property(x => x.DiscountPercent)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Coupon>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Coupons_DiscountPercent",
                    "[DiscountPercent] > 0 AND [DiscountPercent] <= 100"));

            // SLIDER
            modelBuilder.Entity<Slider>()
                .Property(x => x.Title)
                .HasMaxLength(150);

            modelBuilder.Entity<Slider>()
                .Property(x => x.ImageUrl)
                .HasMaxLength(500);

            // WHY CHOOSE US
            modelBuilder.Entity<WhyChooseUs>()
                .Property(x => x.Title)
                .HasMaxLength(150);
        }
    }
}
