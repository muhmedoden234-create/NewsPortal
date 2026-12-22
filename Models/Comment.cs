using System.ComponentModel.DataAnnotations;

namespace NewsPortal.Models;

// Додаткова функція варіанта: коментар користувача до статті
public class Comment
{
    public int Id { get; set; }

    public int ArticleId { get; set; }
    public Article? Article { get; set; }

    // Автор коментаря – користувач Identity
    [StringLength(450)]
    public string UserId { get; set; } = "";

    [StringLength(256)]
    public string UserEmail { get; set; } = "";

    [Display(Name = "Коментар")]
    [Required(ErrorMessage = "Коментар не може бути порожнім.")]
    [StringLength(1000, ErrorMessage = "Коментар – не більше {1} символів.")]
    public string Text { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Ім'я для показу: частина e-mail до «@» (повна адреса іншим не показується)
    public string DisplayName => UserEmail.Contains('@') ? UserEmail[..UserEmail.IndexOf('@')] : UserEmail;
}
