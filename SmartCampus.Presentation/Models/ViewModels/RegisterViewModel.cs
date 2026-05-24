using System.ComponentModel.DataAnnotations;
using SmartCampus.Domain.Enums;

namespace SmartCampus.Presentation.Models.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Ad Soyad gereklidir.")]
    [Display(Name = "Ad Soyad")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta gereklidir.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre gereklidir.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Rol seçiniz.")]
    [Display(Name = "Rol")]
    public Role Role { get; set; } = Role.Student;

    [Required(ErrorMessage = "Bildirim tercihi seçiniz.")]
    [Display(Name = "Bildirim Tercihi")]
    public NotificationType PreferredNotificationType { get; set; } = NotificationType.Email;
}
