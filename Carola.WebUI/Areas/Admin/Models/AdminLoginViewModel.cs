using System.ComponentModel.DataAnnotations;

namespace Carola.WebUI.Areas.Admin.Models;

public sealed class AdminLoginViewModel
{
    [Required(ErrorMessage = "Enter your username."), StringLength(100)] public string Username { get; set; } = "";
    [Required(ErrorMessage = "Enter your password."), StringLength(256), DataType(DataType.Password)] public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}
