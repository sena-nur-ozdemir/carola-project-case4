namespace Carola.WebUI.Models;

public static class PublicImage
{
    private static readonly string[] PlaceholderFolders =
    {
        "/carola/assets/images/car-type/", "/carola/assets/images/brands/",
        "/carola/assets/images/featured-car/", "/carola/assets/images/popular-car/",
        "/carola/assets/images/service/", "/carola/assets/images/sliders/"
    };

    public static string? Url(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        value = value.Trim();
        if (value.Any(char.IsControl) || value.Contains('\\')) return null;
        if (value.StartsWith("/") && !value.StartsWith("//"))
            return PlaceholderFolders.Any(p => value.StartsWith(p, StringComparison.OrdinalIgnoreCase))
                ? null : value;
        return Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
               (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? uri.AbsoluteUri : null;
    }

    public static string? HttpsUrl(string? value) =>
        Uri.TryCreate(value?.Trim(), UriKind.Absolute, out var uri) &&
        uri.Scheme == Uri.UriSchemeHttps && uri.UserInfo.Length == 0 ? uri.AbsoluteUri : null;

    public static string Fuel(string value) => value switch
    {
        "Benzin" => "Petrol",
        "Dizel" => "Diesel",
        "Elektrik" => "Electric",
        "Hibrit" => "Hybrid",
        _ => value
    };

    public static string Transmission(string value) => value switch
    {
        "Otomatik" => "Automatic",
        "Manuel" => "Manual",
        "Yarı Otomatik" => "Semi-automatic",
        _ => value
    };
}
