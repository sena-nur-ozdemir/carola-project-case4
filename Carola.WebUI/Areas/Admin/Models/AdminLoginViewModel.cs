using System.ComponentModel.DataAnnotations;

namespace Carola.WebUI.Areas.Admin.Models;

public sealed class AdminLoginViewModel
{
    [Required, StringLength(100)] public string Username { get; set; } = "";
    [Required, StringLength(256), DataType(DataType.Password)] public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}
