using System.ComponentModel.DataAnnotations;

namespace NewsPortal.Models;

// Параметри новинного сайту з appsettings.json (секція "News")
public class NewsOptions
{
    public const string SectionName = "News";

    [Required]
    public string SiteName { get; set; } = "NewsPortal";

    [Range(2, 50)]
    public int PageSize { get; set; } = 6;

    // Скільки статей показувати в блоці «Найпопулярніше»
    [Range(1, 20)]
    public int TopCount { get; set; } = 5;

    // Скільки коментарів може залишити користувач за годину (захист від спаму)
    [Range(1, 100)]
    public int MaxCommentsPerHour { get; set; } = 10;
}
