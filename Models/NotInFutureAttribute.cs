using System.ComponentModel.DataAnnotations;

namespace NewsPortal.Models;

// Власний атрибут: дата публікації не може бути пізнішою за сьогодні
[AttributeUsage(AttributeTargets.Property)]
public class NotInFutureAttribute : ValidationAttribute
{
    public NotInFutureAttribute() : base("Поле «{0}» не може містити дату, пізнішу за сьогодні.") { }

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is DateTime d && d.Date > DateTime.Today)
            return new ValidationResult(FormatErrorMessage(context.DisplayName), new[] { context.MemberName! });
        if (value is DateTime d2 && d2.Year < 1990)
            return new ValidationResult($"Поле «{context.DisplayName}» – не раніше 1990 року.", new[] { context.MemberName! });
        return ValidationResult.Success;
    }
}
