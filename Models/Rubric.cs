using System.ComponentModel.DataAnnotations;

namespace NewsPortal.Models;

// Довідникова сутність «Рубрика» (сторона «один»)
public class Rubric
{
    public int Id { get; set; }

    [Display(Name = "Назва рубрики")]
    [Required(ErrorMessage = "Вкажіть назву рубрики.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Назва рубрики – від {2} до {1} символів.")]
    public string Name { get; set; } = "";

    [Display(Name = "Опис")]
    [StringLength(300, ErrorMessage = "Опис – не більше {1} символів.")]
    public string? Description { get; set; }

    // Навігаційна властивість: усі статті рубрики
    public List<Article> Articles { get; set; } = new();
}
