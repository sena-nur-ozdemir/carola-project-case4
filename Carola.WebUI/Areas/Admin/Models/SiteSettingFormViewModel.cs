using System.ComponentModel.DataAnnotations;
using Carola.EntityLayer.Entities;
using Carola.WebUI.Models;

namespace Carola.WebUI.Areas.Admin.Models;

public class SiteSettingFormViewModel : IValidatableObject
{
    public int SiteSettingId { get; set; }

    [Required(ErrorMessage = "Enter a site name."), StringLength(80)]
    [Display(Name = "Site name")]
    public string SiteName { get; set; } = "Carola";

    [StringLength(500), Display(Name = "Footer logo URL")]
    public string? LogoUrl { get; set; }

    [StringLength(250), Display(Name = "Footer description")]
    public string? FooterDescription { get; set; }

    [StringLength(180), Display(Name = "Copyright text")]
    public string? CopyrightText { get; set; }

    [EmailAddress(ErrorMessage = "Enter a valid public email address."), StringLength(254)]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Enter a valid phone number."), StringLength(40)]
    public string? Phone { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    [Display(Name = "Instagram URL"), StringLength(500)]
    public string? InstagramUrl { get; set; }

    [Display(Name = "Facebook URL"), StringLength(500)]
    public string? FacebookUrl { get; set; }

    [Display(Name = "YouTube URL"), StringLength(500)]
    public string? YoutubeUrl { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(LogoUrl) && PublicImage.Url(LogoUrl) == null)
            yield return new ValidationResult("Enter a local image path starting with / or a valid HTTP or HTTPS URL.", [nameof(LogoUrl)]);

        foreach (var (field, url) in new[] { (nameof(InstagramUrl), InstagramUrl),
            (nameof(FacebookUrl), FacebookUrl), (nameof(YoutubeUrl), YoutubeUrl) })
        {
            if (!string.IsNullOrWhiteSpace(url) && PublicImage.HttpsUrl(url) == null)
                yield return new ValidationResult("Enter an HTTPS link without credentials.", [field]);
        }
    }

    public SiteSetting ToEntity() => new()
    {
        SiteSettingId = SiteSettingId, SiteName = SiteName.Trim(), LogoUrl = LogoUrl?.Trim(),
        FooterDescription = FooterDescription?.Trim(), CopyrightText = CopyrightText?.Trim(),
        Email = Email?.Trim(), Phone = Phone?.Trim(), Address = Address?.Trim(),
        InstagramUrl = InstagramUrl?.Trim(), FacebookUrl = FacebookUrl?.Trim(), YoutubeUrl = YoutubeUrl?.Trim()
    };
}
