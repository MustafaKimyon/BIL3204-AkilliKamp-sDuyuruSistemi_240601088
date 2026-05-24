using System.ComponentModel.DataAnnotations;

namespace SmartCampus.Presentation.Models.ViewModels;

public class EditAnnouncementViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Başlık gereklidir.")]
    [Display(Name = "Başlık")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "İçerik gereklidir.")]
    [Display(Name = "İçerik")]
    public string Content { get; set; } = string.Empty;
}
