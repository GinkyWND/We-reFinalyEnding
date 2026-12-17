using Microsoft.EntityFrameworkCore;
using MewgenicsCatalog.Models;

namespace MewgenicsCatalog.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (await db.Cats.AnyAsync()) return;

        // ВАЖНО: замените примеры на реальных котиков из Mewgenics
        // (имена, классы и мутации возьмите с фан-вики игры)
        var cats = new List<Cat>
        {
            new() { Name = "Котик 1", CatClass = "Класс A", Age = 2, Mutations = "Мутация X", Description = "Пример кота" },
            new() { Name = "Котик 2", CatClass = "Класс B", Age = 5, Mutations = "Мутация Y", Description = "Пример кота" },
            new() { Name = "Котик 3", CatClass = "Класс A", Age = 1, Mutations = null,        Description = "Пример кота" },
            new() { Name = "Котик 4", CatClass = "Класс C", Age = 7, Mutations = "Мутация Z", Description = "Пример кота" },
            new() { Name = "Котик 5", CatClass = "Класс B", Age = 3, Mutations = null,        Description = "Пример кота" },
            new() { Name = "Котик 6", CatClass = "Класс A", Age = 4, Mutations = "Мутация X", Description = "Пример кота" },
            new() { Name = "Котик 7", CatClass = "Класс C", Age = 6, Mutations = null,        Description = "Пример кота" },
            new() { Name = "Котик 8", CatClass = "Класс B", Age = 2, Mutations = "Мутация Y", Description = "Пример кота" },
        };

        db.Cats.AddRange(cats);
        await db.SaveChangesAsync();
    }
}
