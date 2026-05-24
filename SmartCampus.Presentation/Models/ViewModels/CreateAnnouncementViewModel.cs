using System.ComponentModel.DataAnnotations;

namespace SmartCampus.Presentation.Models.ViewModels;

public class CreateAnnouncementViewModel
{
    [Required(ErrorMessage = "Başlık gereklidir.")]
    [Display(Name = "Başlık")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "İçerik gereklidir.")]
    [Display(Name = "İçerik")]
    public string Content { get; set; } = string.Empty;

    [Required(ErrorMessage = "Duyuru türü seçiniz.")]
    [Display(Name = "Tür")]
    public string AnnouncementType { get; set; } = "exam";

    [Required(ErrorMessage = "Tarih gereklidir.")]
    [DataType(DataType.Date)]
    [Display(Name = "Tarih")]
    public DateTime Date { get; set; } = DateTime.Today;

    [Display(Name = "Konum (Etkinlik)")]
    public string? Location { get; set; }
}
