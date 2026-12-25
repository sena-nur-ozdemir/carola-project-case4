namespace Carola.WebUI.Models;

public static class EnglishDisplay
{
    // Translate branch descriptors only for display. Edit forms keep the stored name.
    public static string BranchName(string name)
    {
        const string airport = " Havalimanı";
        const string centre = " Merkez";
        if (name.EndsWith(airport, StringComparison.Ordinal))
            return name[..^airport.Length] + " Airport";
        if (name.EndsWith(centre, StringComparison.Ordinal))
            return name[..^centre.Length] + " City Centre";
        return name;
    }

    // Older bookings store the original delivery message rather than an error code.
    public static string OfferError(string message) => message switch
    {
        "E-posta modu kapalı veya hatalı. OfferMail ayarlarını kontrol edin." =>
            "Email delivery is disabled or misconfigured. Check the OfferMail settings.",
        "Müşteri e-posta adresi geçersiz." =>
            "The customer email address is invalid.",
        "Sahte test adresine gerçek e-posta gönderilmedi." =>
            "No email was sent to the test address.",
        "Aktif teklif kuponu bulunamadı." =>
            "No active coupon was found for this offer.",
        "Kupon görseli bulunamadı." =>
            "The coupon image could not be found.",
        "Gönderen e-posta ayarı eksik." =>
            "The sender email address is missing or invalid.",
        "SMTP ayarları eksik veya geçersiz." =>
            "The SMTP settings are missing or invalid.",
        "Teklif gönderilemedi. E-posta ayarlarını ve bağlantıyı kontrol edin." =>
            "Unable to send the offer. Check the email settings and connection.",
        "Teklif hazırlanamadı veya gönderilemedi. Ayarları kontrol edin." =>
            "Unable to prepare or send the offer. Check the email settings.",
        _ => message
    };
}
