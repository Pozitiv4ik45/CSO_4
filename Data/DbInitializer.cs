using TeaWebApi.Models;

namespace TeaWebApi.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Teas.Any()) return;

        var teas = new List<Tea>
        {
            new Tea { Name = "Черный чай", Weight = 150, Price = 300 },
            new Tea { Name = "Зеленый чай", Weight = 100, Price = 250 },
            new Tea { Name = "Ромашковый чай", Weight = 300, Price = 400 }
        };

        context.Teas.AddRange(teas);
        context.SaveChanges();
    }
}