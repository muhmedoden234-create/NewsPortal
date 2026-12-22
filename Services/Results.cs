namespace NewsPortal.Services;

// Результати операцій сервісного шару: сторінка вирішує, яке повідомлення показати
public enum SaveResult { Ok, NotFound, Concurrency, Duplicate }

public enum RubricDeleteResult { Ok, NotFound, HasArticles }

// Коментування статей (додаткова функція варіанта 36)
public enum CommentResult { Ok, ArticleNotFound, Empty, TooLong, TooMany }

public enum CommentDeleteResult { Ok, NotFound, NotOwner }

// Рядок таблиці рубрик зі статистикою (проєкція Select – лише потрібні стовпці)
public record RubricRow(int Id, string Name, string? Description, int ArticleCount, int TotalViews, DateTime? LastPublished);

// Показники для головної сторінки
public record NewsStats(int Articles, int Rubrics, int TotalViews, int NewToday, int Comments);
