using FifaApp.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FifaApp.Data;

public static class FifaAppSeed
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
    new Category { Id = 1, Name = "Отбори", Description = "Категория за футболни записи: Отбори.", Icon = "★", IsActive = true },
    new Category { Id = 2, Name = "Играч", Description = "Категория за футболни записи: Играч.", Icon = "★", IsActive = true },
    new Category { Id = 3, Name = "Мачове", Description = "Категория за футболни записи: Мачове.", Icon = "★", IsActive = true },
    new Category { Id = 4, Name = "Класации", Description = "Категория за футболни записи: Класации.", Icon = "★", IsActive = true },
    new Category { Id = 5, Name = "Турнири", Description = "Категория за футболни записи: Турнири.", Icon = "★", IsActive = true }
        );
        modelBuilder.Entity<TopicGroup>().HasData(
    new TopicGroup { Id = 1, Name = "Premier League", Description = "Група „Premier League“ в приложението.", Focus = "Лига", IsActive = true },
    new TopicGroup { Id = 2, Name = "La Liga", Description = "Група „La Liga“ в приложението.", Focus = "Лига", IsActive = true },
    new TopicGroup { Id = 3, Name = "Serie A", Description = "Група „Serie A“ в приложението.", Focus = "Лига", IsActive = true },
    new TopicGroup { Id = 4, Name = "Bundesliga", Description = "Група „Bundesliga“ в приложението.", Focus = "Лига", IsActive = true },
    new TopicGroup { Id = 5, Name = "Национални отбори", Description = "Група „Национални отбори“ в приложението.", Focus = "Лига", IsActive = true }
        );
        modelBuilder.Entity<CatalogItem>().HasData(
    new CatalogItem { Id = 1, Title = "България", CategoryId = 1, TopicGroupId = 5, ShortDescription = "Национален футболен отбор.", Details = "Съдържа информация за състав, история и резултати.", MainInfo = "национален отбор", SecondaryInfo = "Рейтинг: 78", NumericValue = 78m, Rating = 4.5, IsFeatured = true, IsAccessible = true, Tag = "Отбори" },
    new CatalogItem { Id = 2, Title = "Реал Мадрид", CategoryId = 1, TopicGroupId = 2, ShortDescription = "Един от най-успешните клубове в света.", Details = "Клуб с богата история и много европейски титли.", MainInfo = "клуб", SecondaryInfo = "Рейтинг: 91", NumericValue = 91m, Rating = 4.6, IsFeatured = true, IsAccessible = true, Tag = "Отбори" },
    new CatalogItem { Id = 3, Title = "Манчестър Сити", CategoryId = 1, TopicGroupId = 1, ShortDescription = "Силен английски клуб.", Details = "Отбор с модерна игра и високи резултати.", MainInfo = "клуб", SecondaryInfo = "Рейтинг: 90", NumericValue = 90m, Rating = 4.7, IsFeatured = true, IsAccessible = true, Tag = "Отбори" },
    new CatalogItem { Id = 4, Title = "Килиан Мбапе", CategoryId = 2, TopicGroupId = 2, ShortDescription = "Един от най-бързите нападатели.", Details = "Профил с позиция, рейтинг и спортни качества.", MainInfo = "нападател", SecondaryInfo = "Рейтинг: 92", NumericValue = 92m, Rating = 4.8, IsFeatured = true, IsAccessible = true, Tag = "Играч" },
    new CatalogItem { Id = 5, Title = "Шампионска лига", CategoryId = 5, TopicGroupId = 5, ShortDescription = "Най-престижният европейски клубен турнир.", Details = "Събира най-добрите отбори от Европа.", MainInfo = "турнир", SecondaryInfo = "Рейтинг: 95", NumericValue = 95m, Rating = 4.4, IsFeatured = true, IsAccessible = true, Tag = "Турнири" },
    new CatalogItem { Id = 6, Title = "Ел Класико", CategoryId = 3, TopicGroupId = 2, ShortDescription = "Дерби между Реал Мадрид и Барселона.", Details = "Един от най-гледаните футболни двубои.", MainInfo = "дерби", SecondaryInfo = "Рейтинг: 94", NumericValue = 94m, Rating = 4.5, IsFeatured = true, IsAccessible = true, Tag = "Мачове" }
        );
        modelBuilder.Entity<SavedPlan>().HasData(
    new SavedPlan { Id = 1, PlanCode = "FIF-0001", CatalogItemId = 1, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 11), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 11) },
    new SavedPlan { Id = 2, PlanCode = "FIF-0002", CatalogItemId = 2, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 12), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 12) },
    new SavedPlan { Id = 3, PlanCode = "FIF-0003", CatalogItemId = 3, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 13), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 13) },
    new SavedPlan { Id = 4, PlanCode = "FIF-0004", CatalogItemId = 4, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 14), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 14) },
    new SavedPlan { Id = 5, PlanCode = "FIF-0005", CatalogItemId = 5, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 15), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 15) }
        );
        modelBuilder.Entity<Review>().HasData(
    new Review { Id = 1, CatalogItemId = 1, AuthorName = "Богомил Иринчев", Rating = 5, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 16) },
    new Review { Id = 2, CatalogItemId = 2, AuthorName = "Богомил Иринчев", Rating = 4, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 17) },
    new Review { Id = 3, CatalogItemId = 3, AuthorName = "Богомил Иринчев", Rating = 5, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 18) },
    new Review { Id = 4, CatalogItemId = 4, AuthorName = "Богомил Иринчев", Rating = 4, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 19) },
    new Review { Id = 5, CatalogItemId = 5, AuthorName = "Богомил Иринчев", Rating = 5, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 20) }
        );
    }
}
