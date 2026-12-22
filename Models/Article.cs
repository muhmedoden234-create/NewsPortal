using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NewsPortal.Models;

// Основна сутність «Стаття» (сторона «багато»)
public class Article
{
    public int Id { get; set; }

    [Display(Name = "Заголовок")]
    [Required(ErrorMessage = "Заголовок не може бути порожнім.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Заголовок – від {2} до {1} символів.")]
    public string Title { get; set; } = "";

    // Зовнішній ключ: рубрика обирається зі списку
    [Display(Name = "Рубрика")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть рубрику.")]
    public int RubricId { get; set; }

    [Display(Name = "Рубрика")]
    public Rubric? Rubric { get; set; }

    [Display(Name = "Автор")]
    [Required(ErrorMessage = "Вкажіть автора статті.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "Ім'я автора – від {2} до {1} символів.")]
    public string Author { get; set; } = "";

    [Display(Name = "Дата публікації")]
    [DataType(DataType.Date)]
    [NotInFuture]
    public DateTime PublishDate { get; set; } = DateTime.Today;

    [Display(Name = "Кількість переглядів")]
    [Range(0, 100_000_000, ErrorMessage = "Кількість переглядів – від {1} до {2}.")]
    public int Views { get; set; }

    [Display(Name = "Лід (короткий зміст)")]
    [StringLength(400, ErrorMessage = "Лід – не більше {1} символів.")]
    public string? Lead { get; set; }

    [Display(Name = "Текст статті")]
    [Required(ErrorMessage = "Вкажіть текст статті.")]
    [StringLength(8000, MinimumLength = 20, ErrorMessage = "Текст статті – від {2} до {1} символів.")]
    public string Body { get; set; } = "";

    // Маркер паралельності (rowversion) – оптимістичне блокування
    [Timestamp]
    public byte[]? RowVersion { get; set; }

    // Правило варіанта: стаття, опублікована сьогодні, – значок «Нове» (не зберігається в БД)
    [NotMapped]
    public bool IsNew => PublishDate.Date == DateTime.Today;

    [NotMapped]
    public string RubricName => Rubric?.Name ?? "";

    // Абзаци тексту для виведення (порожні рядки розділяють абзаци)
    [NotMapped]
    public IEnumerable<string> Paragraphs =>
        Body.Replace("\r", "").Split("\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
