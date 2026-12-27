using Carola.BusinessLayer.Concrete;
using Carola.DataAccessLayer.Context;
using Carola.DataAccessLayer.EntityFramework;
using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Enums;
using Carola.EntityLayer.Models;
using Carola.WebUI.Areas.Admin.Models;
using Carola.WebUI.Services;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using static Carola.EntityLayer.Enums.ReservationStatus;

// Run with dotnet run --project tests/Carola.Checks. No connection string or mail sender.
var checks = 0;
void Check(string name, bool passed)
{
    if (!passed) throw new Exception($"Failed: {name}");
    checks++;
    Console.WriteLine($"PASS {name}");
}

void MustReject(string name, Action action)
{
    try { action(); }
    catch (InvalidOperationException) { Check(name, true); return; }
    throw new Exception($"Expected rejection: {name}");
}

const string idText = "Soyadı / Surname\nEXAMPLE\nAdı / Given Names\nDEMO\nDoğum Tarihi / Date of Birth\n12.03.1991";
const string licenceText = "1. EXAMPLE\n2. DEMO\n3. 12.03.1991\n4a. 14.05.2015\n9. B";
var driver = DriverLicenseTextParser.ParseWithIdentity(idText, licenceText);
Check("Bilingual Given Name(s) label", driver ==
    DriverLicenseTextParser.ParseWithIdentity(idText.Replace("Given Names", "Given Name(s)"), licenceText));
Check("ID and licence match the five OCR fields", driver.FirstName == "DEMO" && driver.LastName == "EXAMPLE" &&
    driver.BirthDate == new DateTime(1991, 3, 12) && driver.DriverLicenseIssueDate == new DateTime(2015, 5, 14) &&
    driver.DriverLicenseClass == "B" && driver == DriverLicenseTextParser.Parse(licenceText));
MustReject("ID alone cannot supply missing licence fields", () => DriverLicenseTextParser.Parse(idText));
MustReject("Different document owners", () => DriverLicenseTextParser.ParseWithIdentity(idText.Replace("DEMO", "OTHER"), licenceText));
MustReject("Different birth dates", () => DriverLicenseTextParser.ParseWithIdentity(idText.Replace("1991", "1992"), licenceText));
MustReject("ID issue date cannot replace licence issue date", () =>
    DriverLicenseTextParser.ParseWithIdentity(idText + "\nIssue date: 04.05.2020", licenceText.Replace("4a. 14.05.2015", "")));

var start = DateTime.Today.AddDays(2);
var end = start.AddDays(3);
var now = DateTime.UtcNow;
var request = new ReservationRequest(1, start, end, "Test", "Customer", "test@example.invalid",
    null, new(1990, 1, 1), new(2011, 1, 1), "B") { ExpectedBranchId = 2, ExpectedDailyPrice = 100m };
var quote = new ReservationQuote(1, 2, start, end, 3, 100m, 300m);
request.CheckQuote(quote);
MustReject("Price changed", () => request.CheckQuote(quote with { DailyPrice = 101m }));
MustReject("Pickup branch changed", () => request.CheckQuote(quote with { BranchId = 3 }));

using (var store = new BookingReviewStore())
{
    var owner = BookingReviewStore.NewToken();
    var token = store.Create(new(owner, request, 100m));
    Check("Wrong browser cannot consume review", store.Take(token, BookingReviewStore.NewToken()) == null);
    int winners = 0;
    Parallel.For(0, 64, i =>
    {
        if (store.Take(token, owner) != null) Interlocked.Increment(ref winners);
    });
    Check("Exactly one of 64 concurrent review submissions wins", winners == 1);
}

var booking = new Reservation { ReservationId = 1, PickupDate = start, ReturnDate = end, TotalPrice = 300m };
var rows = new[] { booking }.AsQueryable();
Check("Pending blocks overlap", rows.Overlapping(start.AddDays(-1), start.AddDays(1)).Any());
Check("Adjacent bookings allowed at both ends", !rows.Overlapping(end, end.AddDays(1)).Any()
    && !rows.Overlapping(start.AddDays(-1), start).Any());
foreach (var status in new[] { Rejected, Cancelled, Completed })
{
    booking.Status = status;
    Check($"{status} releases dates", !rows.Overlapping(start, end).Any());
}

booking.Status = Pending;
booking.OfferCouponId = 10;
MustReject("Duplicate coupon", () => EfReservationDal.CheckTransition(booking, Pending, Approved));
booking.OfferCouponId = null;
EfReservationDal.CheckTransition(booking, Pending, Approved);
EfReservationDal.ApplyReview(booking, Approved, null, now);
var coupon = booking.OfferCoupon!;
booking.OfferCouponId = 10;
Check("Approval issues 30% for 30 days without repricing", coupon.DiscountPercent == 30m &&
    coupon.ValidFrom == now && coupon.ValidUntil == now.AddDays(30) && booking.TotalPrice == 300m);
Check("Approved blocks overlapping rental", rows.Overlapping(start.AddDays(1), end.AddDays(1)).Any());
MustReject("Stale cancellation after approval", () => EfReservationDal.CheckTransition(booking, Pending, Cancelled));
MustReject("Reapproval", () => EfReservationDal.CheckTransition(booking, Approved, Approved));
MustReject("Premature completion", () => EfReservationDal.CheckTransition(booking, Approved, Completed));

bool Eligible(DateTime time, int attempts = 0, bool live = false) =>
    rows.EligibleForOffer(1, attempts, live, time).Any();
Check("Valid at start", coupon.IsValidAt(now) && Eligible(now));
Check("Invalid before start", !coupon.IsValidAt(now.AddTicks(-1)) && !Eligible(now.AddTicks(-1)));
Check("Expired at exact end", !coupon.IsValidAt(coupon.ValidUntil) && !Eligible(coupon.ValidUntil));
coupon.DiscountPercent = 101m;
Check("Invalid discount", !coupon.IsValidAt(now) && !Eligible(now));
coupon.DiscountPercent = 30m;
booking.OfferEmailAttempts = 1;
booking.OfferEmailStatus = OfferEmailStatus.Failed;
Check("Retry requires latest attempt", !Eligible(now) && Eligible(now, 1));
booking.OfferEmailStatus = OfferEmailStatus.Previewed;
Check("No duplicate preview", !Eligible(now, 1) && Eligible(now, 1, true));
booking.OfferEmailStatus = OfferEmailStatus.Sending;
booking.OfferEmailLastAttemptAt = now;
Check("Sending blocks retry until timeout", !Eligible(now, 1) && Eligible(now.AddMinutes(10), 1));
MustReject("Cancellation during dispatch", () => EfReservationDal.CheckTransition(booking, Approved, Cancelled));
booking.OfferEmailStatus = OfferEmailStatus.Failed;
booking.OfferEmailSentAt = now;
Check("Sent timestamp blocks retry", !Eligible(now, 1));
booking.OfferEmailSentAt = null;
EfReservationDal.CheckTransition(booking, Approved, Cancelled);
EfReservationDal.ApplyReview(booking, Cancelled, null, now);
Check("Cancellation disables coupon and retry", !coupon.IsActive && !coupon.IsValidAt(now) && !Eligible(now, 1));
MustReject("Cancelled booking cannot be approved", () => EfReservationDal.CheckTransition(booking, Cancelled, Approved));
var past = new Reservation { PickupDate = DateTime.Today.AddDays(-2), ReturnDate = DateTime.Today };
MustReject("Past pickup", () => EfReservationDal.CheckTransition(past, Pending, Approved));
past.Status = Approved;
past.OfferCoupon = new Coupon { IsActive = true, ValidFrom = now, ValidUntil = now.AddDays(1),
    Code = "TEST", DiscountPercent = 30m };
EfReservationDal.CheckTransition(past, Approved, Completed);
EfReservationDal.ApplyReview(past, Completed, null, now);
Check("Completion keeps next rental offer", past.OfferCoupon.IsValidAt(now));

// Only translate queries and inspect tracked objects. Never call SaveChanges.
using var db = new CarolaContext(new DbContextOptionsBuilder<CarolaContext>().UseSqlServer().Options);
Check("EF model matches migration snapshot", !db.Database.HasPendingModelChanges());
var conflicts = db.Reservations.Overlapping(start, end);
var search = db.Cars.ListedForRental().Where(c => !conflicts.Any(r => r.CarId == c.CarId));
Check("Availability translates to SQL Server", search.ToQueryString().Contains("NOT EXISTS"));
Check("Offer checks translate to SQL Server", db.Reservations.EligibleForOffer(1, 0, false, now)
    .ToQueryString().Contains("ValidUntil"));

// Generate migration SQL in memory. No database connection is configured.
var sql = db.GetService<IMigrator>().GenerateScript("AddReservationOffers", "AddCouponRedemption");
Check("Redemption migration only adds nullable booking fields",
    sql.Contains("[AppliedCouponId] int NULL") && sql.Contains("[DiscountAmount] decimal(12,2) NULL") &&
    !sql.Contains("UPDATE [Reservations]") && !sql.Contains("ALTER COLUMN") && !sql.Contains("DROP COLUMN"));
Check("Unique index for pending, approved and completed bookings",
    sql.Contains("CREATE UNIQUE INDEX [IX_Reservations_AppliedCouponId]") &&
    sql.Contains($"[Status] IN ({(int)Pending}, {(int)Approved}, {(int)Completed})"));
Check("Coupon foreign key and amount constraint",
    sql.Contains("FK_Reservations_Coupons_AppliedCouponId") && sql.Contains("CK_Reservations_CouponDiscount"));

var issuer = new Reservation
{
    Status = Approved, OfferCouponId = 42, OfferEmailStatus = OfferEmailStatus.Pending, ReservationId = 8,
    Customer = new Customer { Email = request.Email, FirstName = request.FirstName,
        LastName = request.LastName, BirthDate = request.BirthDate },
    OfferCoupon = new Coupon { CouponId = 42, Code = "CAROLA-TEST", DiscountPercent = 30m,
        ValidFrom = now, ValidUntil = now.AddDays(30), IsActive = true }
};
var claim = (request with { CouponCode = " carola-test " }).GetCouponClaim()!;
var priced = claim.Apply(quote, issuer, false, now);
Check("Original amount, discount and net total", priced.OriginalTotal == 300m &&
    priced.DiscountAmount == 90m && priced.TotalPrice == 210m && priced.AppliedCouponId == 42 && quote.TotalPrice == 300m);
Check("Email-only preview agrees with verified quote",
    new CouponClaim("CAROLA-TEST", " TEST@EXAMPLE.INVALID ").Apply(quote, issuer, false, now) == priced);
Check("Round to two decimal places", claim.Apply(quote with { TotalPrice = 100.05m }, issuer, false, now)
    .DiscountAmount == 30.02m);
Check("No code means no coupon", request.GetCouponClaim() == null);
MustReject("Wrong coupon", () => (claim with { Code = "OTHER" }).Apply(quote, issuer, false, now));
MustReject("Wrong email", () => (claim with { Email = "other@example.invalid" }).Apply(quote, issuer, false, now));
MustReject("Wrong first name", () => (claim with { FirstName = "Other" }).Apply(quote, issuer, false, now));
MustReject("Wrong surname", () => (claim with { LastName = "Other" }).Apply(quote, issuer, false, now));
MustReject("Wrong birth date", () => (claim with { BirthDate = start }).Apply(quote, issuer, false, now));
MustReject("Unissued code", () => claim.Apply(quote, null, false, now));
MustReject("No stacking", () => claim.Apply(priced, issuer, false, now));
MustReject("Expired at submission", () => claim.Apply(quote, issuer, false, now.AddDays(30)));
MustReject("Too early", () => claim.Apply(quote, issuer, false, now.AddTicks(-1)));
issuer.OfferCoupon.IsActive = false;
MustReject("Inactive coupon", () => claim.Apply(quote, issuer, false, now));
issuer.OfferCoupon.IsActive = true;
issuer.Status = Cancelled;
MustReject("Cancelled source booking", () => claim.Apply(quote, issuer, false, now));
issuer.Status = Completed;
var confirmed = request with { CouponCode = claim.Code, ExpectedCouponId = 42, ExpectedDiscount = 90m };
confirmed.CheckQuote(claim.Apply(quote, issuer, false, now));
MustReject("Discount changed during review", () => confirmed.CheckQuote(priced with { DiscountAmount = 80m }));
MustReject("Coupon silently removed", () => confirmed.CheckQuote(quote));
MustReject("Coupon replaced", () => confirmed.CheckQuote(priced with { AppliedCouponId = 43 }));

issuer.Status = Approved;
var redemption = new Reservation { AppliedCouponId = 42, DiscountAmount = 90m, TotalPrice = 210m };
var ledger = new[] { issuer, redemption }.AsQueryable();
foreach (var status in new[] { Pending, Approved, Completed })
{
    redemption.Status = status;
    MustReject($"Second redemption blocked for {status}", () =>
        claim.Apply(quote, issuer, ledger.UsedCoupons().Contains(42), now));
    Check($"No repeat offer email while {status}", !ledger.EligibleForOffer(8, 0, true, now).Any());
}
foreach (var status in new[] { Cancelled, Rejected })
{
    redemption.Status = Pending;
    EfReservationDal.CheckTransition(redemption, Pending, status);
    EfReservationDal.ApplyReview(redemption, status, "Test", now);
    Check($"{status} releases coupon and preserves history",
        claim.Apply(quote, issuer, ledger.UsedCoupons().Contains(42), now) == priced &&
        redemption.AppliedCouponId == 42 && redemption.TotalPrice == 210m && redemption.DiscountAmount == 90m);
}

var demo = new EfDemoContentDal(db);
DemoContentResult Stage() => demo.StageMissing(db.Brands.Local.ToList(), db.Categories.Local.ToList(),
    db.Locations.Local.ToList(), db.Branches.Local.ToList(), db.Cars.Local
        .Select(c => new EfDemoContentDal.DemoCarKey(c.PlateNumber, c.Brand.BrandName, c.Model)).ToList(),
    db.Sliders.Local.Any(), db.WhyChooseUsItems.Local.Any());
Check("Empty demo catalog", Stage() == new DemoContentResult(9, 3, 6, 4, 6, 3, 4));
var car = db.Cars.Local.Single(c => c.PlateNumber == "DEMO-BMW320");
var listed = new[] { car }.AsQueryable().ListedForRental();
Check("Active car and related records allow listing", listed.Any());
car.IsUnderMaintenance = true;
Check("Maintenance hides vehicle", !listed.Any());
car.IsUnderMaintenance = false;
car.Brand.IsActive = false;
Check("Inactive brand hides vehicle", !listed.Any());
car.Brand.IsActive = true;
car.Category.IsActive = false;
Check("Inactive category hides vehicle", !listed.Any());
car.Category.IsActive = true;
car.Branch.IsActive = false;
Check("Inactive branch hides vehicle", !listed.Any());
car.Branch.IsActive = true;
car.Branch.Location.IsActive = false;
Check("Inactive location hides vehicle", !listed.Any());
car.Branch.Location.IsActive = true;
car.PlateNumber = " demo- bmw320 ";
car.Model = "Custom";
car.ImageUrl = "/custom.jpg";
car.IsActive = false;
Check("Inactive vehicle is hidden", !listed.Any());
car.Branch.ImageUrl = "";
car.Category.ImageUrl = "";
db.Cars.Local.Single(c => c.Model == "Egea").PlateNumber = "CUSTOM";
db.Locations.Local.Single(l => l.City == "İstanbul").City = "istanbul";
Check("Repeat stages nothing with normalized plate", Stage() == new DemoContentResult(0, 0, 0, 0, 0, 0, 0));
Check("Existing data preserved", car.ImageUrl == "/custom.jpg" && !car.IsActive
    && car.Branch.ImageUrl == "" && car.Category.ImageUrl == "");
var slides = db.Sliders.Local.ToList();
slides[0].ImageUrl = "";
slides[1].ImageUrl = "/custom.jpg";
slides[2].ImageUrl = "";
slides[2].IsActive = false;
var categories = db.Categories.Local.ToList();
categories.Add(new Category { CategoryName = car.Category.CategoryName, IsActive = true });
Check("Only unique active blank images filled", EfDemoContentDal.FillBlankImages(slides, categories)
    == new PortfolioImageResult(1, 0) && slides[1].ImageUrl == "/custom.jpg"
    && slides[2].ImageUrl == "" && car.Category.ImageUrl == "");
Check("Repeat image fill is a no-op", EfDemoContentDal.FillBlankImages(slides, categories)
    == new PortfolioImageResult(0, 0));
db.ChangeTracker.Clear();
db.Locations.Add(new Location { City = "İzmir", LocationName = "İzmir", IsActive = false });
db.Sliders.Add(new Slider { Title = "Existing", IsActive = false });
db.WhyChooseUsItems.Add(new WhyChooseUs { Title = "Existing", IsActive = true });
Check("Inactive location and existing homepage sections respected",
    Stage() == new DemoContentResult(8, 3, 6, 3, 5, 0, 0));

static bool ValidForm(object form) =>
    Validator.TryValidateObject(form, new ValidationContext(form), new List<ValidationResult>(), true);

var settingsForm = new SiteSettingFormViewModel
{
    SiteName = "  Demo  ", LogoUrl = "/carola/assets/images/footer-logo.png",
    InstagramUrl = "https://example.invalid/profile"
};
Check("Site settings accept local branding and trim the name",
    ValidForm(settingsForm) && settingsForm.ToEntity().SiteName == "Demo");
settingsForm.LogoUrl = "//example.invalid/logo.png";
Check("Reject protocol-relative logos", !ValidForm(settingsForm));
settingsForm.LogoUrl = "javascript:void(0)";
Check("Reject executable logo URLs", !ValidForm(settingsForm));
settingsForm.LogoUrl = null;
settingsForm.InstagramUrl = "https://user@example.invalid/";
Check("Reject social links containing credentials", !ValidForm(settingsForm));
settingsForm.InstagramUrl = null;
settingsForm.SiteName = " ";
Check("Require a site name", !ValidForm(settingsForm));

var feedback = new CarReviewFormViewModel
{
    CarId = 1, CustomerName = "Fictional QA", Comment = new string('a', 1000)
};
foreach (var score in new[] { 0, 1, 5, 6 })
{
    feedback.Rating = score;
    Check($"Review rating boundary {score}", ValidForm(feedback) == (score is 1 or 5));
}
feedback.Rating = 4;
feedback.Comment += "x";
Check("Reject reviews over 1000 characters", !ValidForm(feedback));
feedback.Comment = " ";
Check("Reject whitespace-only reviews", !ValidForm(feedback));
feedback.Comment = "Test only";
feedback.CarId = 0;
Check("Review must refer to a car", !ValidForm(feedback));

var trip = new AssistantPreferences();
AssistantRequest.ReadNumbers("two adults and a 10-year-old child, under 2,000 try per day for 3 days", trip);
Check("Family seats exclude age and duration", trip.Seats == 3 && trip.Days == 3);
Check("Daily budget is separate from duration", trip.Budget == 2000 && !trip.TotalBudget);
AssistantRequest.ReadNumbers("budget of 5100 tl total", trip);
Check("Follow-up keeps prior duration", trip.TotalBudget && trip.Budget == 5100 && trip.Days == 3);
AssistantRequest.ReadNumbers("from 2031-04-01 to 2031-04-05", trip);
Check("Dated request replaces estimated duration", trip.Days == 4 && trip.Pickup == new DateTime(2031, 4, 1));
Check("Assistant and booking share total calculation", ReservationQuote.CalculateTotal(1250.50m, 4) == 5002m);
MustReject("Reject a zero day estimate", () => ReservationQuote.CalculateTotal(10, 0));
MustReject("Reject excessive price", () => ReservationQuote.CalculateTotal(9999999999.99m, 2));
MustReject("Reject incomplete dates", () => AssistantRequest.ReadNumbers("on 2031-05-01", new()));
MustReject("Reject malformed calendar date", () => AssistantRequest.ReadNumbers("2031-02-31 to 2031-03-04", new()));
MustReject("Reject reversed range", () => AssistantRequest.ReadNumbers("2031-04-02 to 2031-04-01", new()));
MustReject("Reject unsupported currency", () => AssistantRequest.ReadNumbers("under 120 usd", new()));
MustReject("Keep email out of prompts", () => AssistantRequest.SafeRequest("qa@example.invalid"));
MustReject("Keep driver numbers out of prompts", () => AssistantRequest.SafeRequest("12345678901"));
MustReject("Keep coupon codes out of prompts", () => AssistantRequest.SafeRequest("carola-aaaabbbbcccc"));
Check("Only safe travel words reach model", AssistantRequest.SafeRequest("fictionalname family car 2029-01-03") == "family car");
Check("Turkish location matching", AssistantRequest.Normalize("İSTANBUL Kadıköy Gökçen") == "istanbul kadikoy gokcen");
var demoCars = db.Cars.Local.ToList();
var preferences = new AssistantPreferences();
AssistantRequest.ReadFleet("toyota automatic hybrid suv in istanbul", preferences, demoCars);
Check("Car specifications and city", preferences.Brand == "Toyota" && preferences.City == "İstanbul"
    && preferences.Category == "SUV" && preferences.Transmission == "Otomatik" && preferences.Fuel == "Hibrit");
AssistantRequest.ReadFleet("istanbul airport", preferences, demoCars);
Check("Follow-up airport filter", preferences.Airport && preferences.Branch == "İstanbul Havalimanı" && preferences.Brand == "Toyota");
foreach (var branch in new[] { "Kadıköy", "Kadikoy" })
{
    var query = AssistantRequest.Normalize($"Is the BMW 320i available at {branch} City Centre for my selected dates? 2026-12-28 to 2026-12-29");
    var dateFilters = new AssistantPreferences();
    AssistantRequest.ReadNumbers(query, dateFilters);
    AssistantRequest.ReadFleet(query, dateFilters, demoCars);
    Check($"Selected dates, model and branch in {branch}", dateFilters.Brand == "BMW" && dateFilters.Model == "320i"
        && dateFilters.Branch == "Kadıköy Merkez" && dateFilters.City == "İstanbul" && dateFilters.Budget == null
        && dateFilters.Pickup == new DateTime(2026, 12, 28) && dateFilters.Return == new DateTime(2026, 12, 29));
}
foreach (var city in new[] { "Istanbul", "İstanbul" })
{
    var dateFilters = new AssistantPreferences();
    AssistantRequest.ReadFleet(AssistantRequest.Normalize($"Find a BMW in {city} for my selected dates."), dateFilters, demoCars);
    Check($"Brand search in {city} without a budget", dateFilters.Brand == "BMW" && dateFilters.City == "İstanbul"
        && dateFilters.Branch == null && dateFilters.Model == null && dateFilters.Budget == null);
}
MustReject("Date qualifiers do not hide unknown brands", () => AssistantRequest.ReadFleet("unknownbrand for my chosen dates", new(), demoCars));
MustReject("Unknown brand is not silently ignored", () => AssistantRequest.ReadFleet("unknownbrand suv", new(), demoCars));
var durationBudget = new AssistantPreferences();
AssistantRequest.ReadNumbers("a budget of 5000 try for three days", durationBudget);
Check("Trip budget with duration defaults to total", durationBudget.TotalBudget && durationBudget.Days == 3);
AssistantRequest.ReadNumbers("instead 2000 try per day", durationBudget);
Check("Explicit daily budget overrides total", !durationBudget.TotalBudget && durationBudget.Budget == 2000);

// Simulate transport failures here. Actual inference is tested separately with local Ollama.
var transport = new AssistantTestHandler();
using var localHttp = new HttpClient(transport) { BaseAddress = new Uri("http://127.0.0.1:11434/") };
var advisor = new OllamaClient(localHttp);
var safeWords = AssistantRequest.SafeRequest("fictionalname two adults in fictionalcity 2031-05-12");
try
{
    await advisor.InterpretAsync(safeWords, default);
    throw new Exception("Assistant accepted malformed model output");
}
catch (System.Text.Json.JsonException)
{
    Check("Malformed model output rejected", true);
}
Check("Model input excludes private text and dates", transport.LastRequest.Contains("two adults")
    && !transport.LastRequest.Contains("fictional") && !transport.LastRequest.Contains("2031"));
transport.Content = "99";
try
{
    await advisor.PickAsync(["economy"], [new(1500m, 5, 410, true, 2024)], default);
    throw new Exception("Assistant accepted an invented candidate");
}
catch (System.Text.Json.JsonException)
{
    Check("Model cannot choose outside the verified shortlist", true);
}
transport.Content = null;
try
{
    await advisor.InterpretAsync("family car", default);
    throw new Exception("Assistant returned a fabricated fallback");
}
catch (HttpRequestException)
{
    Check("Unavailable local model produces no recommendation", true);
}
Console.WriteLine($"{checks} offline checks passed.");

class AssistantTestHandler : HttpMessageHandler
{
    public string LastRequest { get; private set; } = "";
    public string? Content { get; set; } = "invalid json";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        LastRequest = await request.Content!.ReadAsStringAsync(token);
        if (Content == null) throw new HttpRequestException("Simulated offline model");
        return new HttpResponseMessage
        {
            Content = System.Net.Http.Json.JsonContent.Create(new { done_reason = "stop", message = new { content = Content } })
        };
    }
}
