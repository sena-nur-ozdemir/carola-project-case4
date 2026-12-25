using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Enums;
using Carola.EntityLayer.Models;
using Carola.WebUI.Models;

namespace Carola.WebUI.Services;

public sealed class ReservationOfferMailSender : IReservationOfferSender
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ReservationOfferMailSender> _logger;

    private string Mode => _configuration["OfferMail:Mode"] ??
        (_environment.IsDevelopment() ? "Preview" : "Disabled");

    public bool IsLiveDelivery => string.Equals(Mode, "Smtp", StringComparison.OrdinalIgnoreCase);

    public ReservationOfferMailSender(IConfiguration configuration, IWebHostEnvironment environment,
        ILogger<ReservationOfferMailSender> logger)
    {
        _configuration = configuration;
        _environment = environment;
        _logger = logger;
    }

    public async Task<OfferDeliveryResult> SendAsync(Reservation r)
    {
        bool preview = _environment.IsDevelopment() &&
            string.Equals(Mode, "Preview", StringComparison.OrdinalIgnoreCase);
        if (!preview && !IsLiveDelivery)
            return new(OfferEmailStatus.Failed, "Email delivery is disabled or misconfigured. Check the OfferMail settings.");

        if (!MailAddress.TryCreate(r.Customer.Email, out var recipient) ||
            !recipient.Address.Equals(r.Customer.Email, StringComparison.OrdinalIgnoreCase))
            return new(OfferEmailStatus.Failed, "The customer email address is invalid.");

        if (!preview && recipient.Host.EndsWith(".invalid", StringComparison.OrdinalIgnoreCase))
            return new(OfferEmailStatus.Skipped, "No email was sent to the test address.");

        var coupon = r.OfferCoupon;
        if (r.Status != ReservationStatus.Approved || coupon == null || !coupon.IsValidAt(DateTime.UtcNow))
            return new(OfferEmailStatus.Failed, "No active coupon was found for this offer.");

        var imagePath = Path.Combine(_environment.WebRootPath, "carola-offers", "coupon-30.png");
        if (!File.Exists(imagePath))
            return new(OfferEmailStatus.Failed, "The coupon image could not be found.");

        string? from = preview ? "no-reply@carola.example.invalid" : _configuration["OfferMail:From"];
        if (string.IsNullOrWhiteSpace(from) || !MailAddress.TryCreate(from, out var sender))
            return new(OfferEmailStatus.Failed, "The sender email address is missing or invalid.");

        string? host = _configuration["OfferMail:Host"];
        string? username = _configuration["OfferMail:Username"];
        string? password = _configuration["OfferMail:Password"];
        int port = 587;
        if (!preview &&
            (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(username) ||
             string.IsNullOrWhiteSpace(password) ||
             (_configuration["OfferMail:Port"] is string configuredPort &&
              (!int.TryParse(configuredPort, out port) || port < 1 || port > 65535))))
            return new(OfferEmailStatus.Failed, "The SMTP settings are missing or invalid.");

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        try
        {
            using var message = new MailMessage(new MailAddress(sender.Address, "Carola"), recipient)
            {
                Subject = $"Carola | Booking #{r.ReservationId} confirmed + 30% rental offer",
                SubjectEncoding = Encoding.UTF8,
                BodyEncoding = Encoding.UTF8
            };
            message.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(
                RenderText(r, coupon), Encoding.UTF8, MediaTypeNames.Text.Plain));
            var htmlView = AlternateView.CreateAlternateViewFromString(
                RenderHtml(r, coupon, "cid:carola-coupon"), Encoding.UTF8, MediaTypeNames.Text.Html);
            message.AlternateViews.Add(htmlView);
            htmlView.LinkedResources.Add(new LinkedResource(imagePath, "image/png")
            {
                ContentId = "carola-coupon",
                TransferEncoding = TransferEncoding.Base64
            });

            if (preview)
            {
                string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Carola", "MailPreview");
                Directory.CreateDirectory(folder);
                string imageData = "data:image/png;base64," + Convert.ToBase64String(
                    await File.ReadAllBytesAsync(imagePath, timeout.Token));
                await File.WriteAllTextAsync(Path.Combine(folder, $"booking-{r.ReservationId}-offer.html"),
                    RenderHtml(r, coupon, imageData), Encoding.UTF8, timeout.Token);
                using var client = new SmtpClient("localhost")
                {
                    DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,
                    PickupDirectoryLocation = folder,
                    EnableSsl = false
                };
                await client.SendMailAsync(message, timeout.Token);
                return new(OfferEmailStatus.Previewed);
            }
            else
            {
                using var client = new SmtpClient(host!, port)
                {
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    EnableSsl = true, 
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(username, password)
                };
                await client.SendMailAsync(message, timeout.Token);
                return new(OfferEmailStatus.Sent);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Offer delivery failed for reservation {ReservationId}: {ErrorType}",
                r.ReservationId, ex.GetType().Name);
            return new(OfferEmailStatus.Failed,
                "Unable to send the offer. Check the email settings and connection.");
        }
    }

    private static string Money(decimal value) =>
        "₺" + value.ToString("N2", CultureInfo.GetCultureInfo("en-US"));

    private static string Date(DateTime value) =>
        value.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("en-US"));

    private static string H(string? value) => WebUtility.HtmlEncode(value ?? "");

    private static string Vehicle(Reservation r) => $"{r.Car.Brand.BrandName} {r.Car.Model} ({r.Car.ModelYear})";

    private static string Location(Branch branch) => $"{EnglishDisplay.BranchName(branch.BranchName)} — {branch.Location.City}";

    private static string Duration(Reservation r)
    {
        int days = (r.ReturnDate.Date - r.PickupDate.Date).Days;
        return days == 1 ? "1 day" : $"{days} days";
    }

    private static string DiscountSummary(Reservation r) => r.DiscountAmount is decimal amount
        ? $"Original total: {Money(r.TotalPrice + amount)} · Coupon discount: −{Money(amount)}"
        : "";

    private static string RenderText(Reservation r, Coupon coupon) => $"""
        CAROLA | Booking confirmed
        Hello {r.Customer.FirstName},
        Your rental request #{r.ReservationId} has been approved.
        Vehicle: {Vehicle(r)}
        {PublicImage.Transmission(r.Car.TransmissionType)} | {PublicImage.Fuel(r.Car.FuelType)} | {r.Car.SeatCount} {(r.Car.SeatCount == 1 ? "seat" : "seats")}
        Pickup: {Date(r.PickupDate)} — {Location(r.PickupBranch)}
        Return: {Date(r.ReturnDate)} — {Location(r.ReturnBranch)}
        Duration: {Duration(r)}
        Daily rate: {Money(r.DailyPriceSnapshot)}
        {DiscountSummary(r)}
        Total rental price: {Money(r.TotalPrice)}
        No payment has been collected online.

        Your next rental offer: {coupon.DiscountPercent:0}% off
        Coupon code: {coupon.Code}
        Offer valid until {coupon.ValidUntil.ToString("dd MMM yyyy HH:mm:ss", CultureInfo.InvariantCulture)} UTC.
        Enter this single-use code on the booking page with the same email and driver details.
        This offer does not change the total of this confirmed booking.
        Thank you for choosing Carola.
        """;

    private static string RenderHtml(Reservation r, Coupon coupon, string imageSource) => $$"""
        <!doctype html>
        <html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
        <title>Carola booking confirmed</title></head>
        <body style="margin:0;background:#f1f1f2;font-family:Arial,sans-serif;color:#151515">
        <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="background:#f1f1f2">
        <tr><td align="center" style="padding:24px 12px">
        <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="max-width:620px;background:#fff;border-radius:12px">
        <tr><td style="background:#151515;padding:24px 28px;color:#fff;font-size:30px;font-weight:bold;border-radius:12px 12px 0 0">Car<span style="color:#ff2d41">ola</span></td></tr>
        <tr><td style="padding:30px 28px">
          <p style="margin:0 0 10px;color:#167b49;font-size:13px;font-weight:bold">BOOKING CONFIRMED · #{{r.ReservationId}}</p>
          <h1 style="font-size:31px;line-height:1.15;margin:0 0 16px">Your ride is ready.</h1>
          <p style="font-size:16px;line-height:1.6">Hello {{H(r.Customer.FirstName)}}, your rental request has been approved. Here is your booking offer.</p>
          <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="background:#f6f6f6;border-radius:8px;font-size:14px">
            <tr><td colspan="2" style="padding:18px 16px 8px;font-size:21px;font-weight:bold">{{H(Vehicle(r))}}</td></tr>
            <tr><td colspan="2" style="padding:0 16px 16px;color:#666">{{H(PublicImage.Transmission(r.Car.TransmissionType))}} · {{H(PublicImage.Fuel(r.Car.FuelType))}} · {{r.Car.SeatCount}} {{(r.Car.SeatCount == 1 ? "seat" : "seats")}}</td></tr>
            <tr><td style="padding:12px 16px;border-top:1px solid #dedede">Pickup</td><td align="right" style="padding:12px 16px;border-top:1px solid #dedede"><strong>{{Date(r.PickupDate)}}</strong><br>{{H(Location(r.PickupBranch))}}</td></tr>
            <tr><td style="padding:12px 16px;border-top:1px solid #dedede">Return</td><td align="right" style="padding:12px 16px;border-top:1px solid #dedede"><strong>{{Date(r.ReturnDate)}}</strong><br>{{H(Location(r.ReturnBranch))}}</td></tr>
            <tr><td style="padding:12px 16px;border-top:1px solid #dedede">Duration</td><td align="right" style="padding:12px 16px;border-top:1px solid #dedede">{{Duration(r)}}</td></tr>
            <tr><td style="padding:12px 16px;border-top:1px solid #dedede">Daily rate</td><td align="right" style="padding:12px 16px;border-top:1px solid #dedede">{{Money(r.DailyPriceSnapshot)}}</td></tr>
            {{(r.DiscountAmount.HasValue ? $"<tr><td colspan='2' style='padding:12px 16px'>{H(DiscountSummary(r))}</td></tr>" : "")}}
            <tr><td style="padding:16px;border-top:1px solid #dedede;font-weight:bold">Rental total</td><td align="right" style="padding:16px;border-top:1px solid #dedede;color:#eb263a;font-size:21px;font-weight:bold">{{Money(r.TotalPrice)}}</td></tr>
          </table>
          <p style="font-size:13px;color:#666;line-height:1.5">No payment has been collected online.</p>
          <h2 style="font-size:23px;margin:28px 0 12px">A little something for your next trip</h2>
          <img src="{{imageSource}}" width="564" alt="{{coupon.DiscountPercent:0}}% off your next rental" style="display:block;width:100%;max-width:564px;height:auto;border-radius:8px">
          <div style="text-align:center;padding:18px 8px;background:#f6f6f6;border-radius:8px;margin-top:12px">
            <div style="font-size:12px;color:#666;font-weight:bold">YOUR OFFER CODE</div>
            <div style="font-family:monospace;font-size:16px;font-weight:bold;overflow-wrap:anywhere;word-break:break-all;margin:10px 0;color:#151515">{{H(coupon.Code)}}</div>
            <div style="font-size:12px;color:#666">Valid until {{coupon.ValidUntil.ToString("dd MMM yyyy HH:mm:ss", CultureInfo.InvariantCulture)}} UTC</div>
          </div>
          <p style="font-size:13px;color:#666;line-height:1.5">Enter this single-use code on the booking page with the same email and driver details for {{coupon.DiscountPercent:0}}% off your next rental. It does not reduce the total of this booking.</p>
        </td></tr>
        <tr><td style="background:#151515;color:#dedede;padding:20px 28px;font-size:13px;line-height:1.5;border-radius:0 0 12px 12px">Carola · Thank you for choosing us.</td></tr>
        </table></td></tr></table>
        </body></html>
        """;
}
