using System.Globalization;

namespace NewsPortal.Models;

// Форматування дат і чисел для сторінок
public static class Dates
{
    private static readonly CultureInfo Uk = new("uk-UA");

    public static string Ua(this DateTime d) => d.ToString("dd.MM.yyyy");
    public static string UaTime(this DateTime d) => d.ToString("dd.MM.yyyy HH:mm");
    // «22 грудня 2026»
    public static string UaLong(this DateTime d) => d.ToString("d MMMM yyyy", Uk);
    // «вівторок, 22 грудня 2026»
    public static string UaFull(this DateTime d) => d.ToString("dddd, d MMMM yyyy", Uk);

    // Відмінювання: 1 перегляд, 2 перегляди, 5 переглядів
    public static string ViewsText(this int n) => $"{n.ToString("N0", Uk)} {Plural(n, "перегляд", "перегляди", "переглядів")}";
    public static string ArticlesWord(this int n) => $"{n} {Plural(n, "стаття", "статті", "статей")}";
    public static string CommentsWord(this int n) => $"{n} {Plural(n, "коментар", "коментарі", "коментарів")}";

    public static string Plural(int n, string one, string few, string many)
    {
        int m100 = Math.Abs(n) % 100, m10 = m100 % 10;
        if (m100 is >= 11 and <= 14) return many;
        return m10 switch { 1 => one, >= 2 and <= 4 => few, _ => many };
    }
}
