using NewsPortal.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace NewsPortal.Data;

// Контекст бази даних: новинний сайт + таблиці ASP.NET Core Identity
public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Rubric> Rubrics => Set<Rubric>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);          // обов'язково: конфігурація таблиць Identity

        modelBuilder.Entity<Rubric>(e =>
        {
            e.HasIndex(r => r.Name).IsUnique();      // назва рубрики унікальна (маршрут /Rubrics/Info/{rubric})
        });

        modelBuilder.Entity<Article>(e =>
        {
            e.HasOne(a => a.Rubric)
             .WithMany(r => r.Articles)
             .HasForeignKey(a => a.RubricId)
             .OnDelete(DeleteBehavior.Restrict);     // не видаляти рубрику, у якій є статті
            e.Property(a => a.PublishDate).HasColumnType("date");
            e.HasIndex(a => a.PublishDate);          // стрічка сортується за датою
            e.HasIndex(a => a.Views);
        });

        modelBuilder.Entity<Comment>(e =>
        {
            e.HasOne(c => c.Article)
             .WithMany()
             .HasForeignKey(c => c.ArticleId)
             .OnDelete(DeleteBehavior.Cascade);      // коментарі видаляються разом зі статтею
            e.HasOne<IdentityUser>()
             .WithMany()
             .HasForeignKey(c => c.UserId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(c => new { c.ArticleId, c.CreatedAt });
        });

        SeedData.Seed(modelBuilder);                 // початкові дані (HasData)
    }
}
