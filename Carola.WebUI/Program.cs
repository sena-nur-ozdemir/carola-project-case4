using Carola.BusinessLayer.Abstract;
using Carola.BusinessLayer.Concrete;
using Carola.DataAccessLayer.Abstract;
using Carola.DataAccessLayer.Concrete;
using Carola.DataAccessLayer.EntityFramework;
using Carola.EntityLayer.Entities;
using Carola.DataAccessLayer.Context;
using Microsoft.EntityFrameworkCore;
using Carola.WebUI.Security;
using Carola.WebUI.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Threading.RateLimiting;

// Doğrulama mesajlarının dili değişirken tarih ve sayı biçimleri korunur.
System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo("en-GB");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
    options.Conventions.Add(new AdminAuthorizationConvention()));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Account/Login";
        options.Cookie.Name = "Carola.Admin";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(4);
        options.SlidingExpiration = false;
    });

builder.Services.AddAuthorization(options =>
    options.AddPolicy("AdminOnly", policy => policy.RequireAuthenticatedUser().RequireRole("Admin")));

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("assistant", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 12, Window = TimeSpan.FromMinutes(1) }));
    options.AddPolicy("booking-coupon", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 15, Window = TimeSpan.FromMinutes(1) }));
    options.AddPolicy("booking-ocr", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        }));
    options.AddPolicy("admin-login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 8,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        }));
});

var connectionString = builder.Configuration
    .GetConnectionString("CarolaConnection")
    ?? throw new InvalidOperationException(
        "The CarolaConnection connection string is missing.");

builder.Services.AddDbContext<CarolaContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IBrandDal, EfBrandDal>();
builder.Services.AddScoped<IBrandService, BrandManager>();
builder.Services.AddScoped<ICategoryDal, EfCategoryDal>();
builder.Services.AddScoped<ICategoryService, CategoryManager>();
builder.Services.AddScoped<ILocationDal, EfLocationDal>();
builder.Services.AddScoped<ILocationService, LocationManager>();
builder.Services.AddScoped<IBranchDal, EfBranchDal>();
builder.Services.AddScoped<IBranchService, BranchManager>();
builder.Services.AddScoped<ICarDal, EfCarDal>();
builder.Services.AddScoped<ICarService, CarManager>();
builder.Services.AddScoped<ICarReviewDal, EfCarReviewDal>();
builder.Services.AddScoped<ICarReviewService, CarReviewManager>();
builder.Services.AddScoped<IAssistantService, AssistantManager>();
builder.Services.AddHttpClient<IRentalAdvisor, OllamaClient>(client =>
{
    client.BaseAddress = new Uri("http://127.0.0.1:11434/");
    client.Timeout = TimeSpan.FromSeconds(75);
    client.MaxResponseContentBufferSize = 32 * 1024;
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    UseProxy = false, AllowAutoRedirect = false, UseCookies = false
});
builder.Services.AddScoped<ISliderDal, EfSliderDal>();
builder.Services.AddScoped<ISliderService, SliderManager>();
builder.Services.AddScoped<IWhyChooseUsDal, EfWhyChooseUsDal>();
builder.Services.AddScoped<IWhyChooseUsService, WhyChooseUsManager>();

builder.Services.AddScoped<IGenericDal<SiteSetting>, GenericRepository<SiteSetting>>();
builder.Services.AddScoped<ISiteSettingService, SiteSettingManager>();

builder.Services.AddScoped<IDashboardDal, EfDashboardDal>();
builder.Services.AddScoped<IDashboardService, DashboardManager>();
builder.Services.AddScoped<IDemoContentDal, EfDemoContentDal>();
builder.Services.AddScoped<IDemoContentService, DemoContentManager>();
builder.Services.AddScoped<IReservationDal, EfReservationDal>();
builder.Services.AddScoped<IReservationService, ReservationManager>();
builder.Services.AddScoped<IReservationOfferService, ReservationOfferManager>();
builder.Services.AddScoped<IReservationOfferSender, ReservationOfferMailSender>();

builder.Services.AddSingleton<BookingReviewStore>();
builder.Services.AddSingleton<IDriverLicenseOcrService>(services =>
{
    var config = services.GetRequiredService<IConfiguration>();
    var windowsDefault = @"C:\Program Files\Tesseract-OCR\tesseract.exe";
    var executable = config["Ocr:Executable"] ?? (OperatingSystem.IsWindows() && File.Exists(windowsDefault) ? windowsDefault : "tesseract");
    return new TesseractDriverLicenseOcrService(executable, config["Ocr:Languages"] ?? "tur+eng");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
