using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sklep_Internetowy_Adrian.Data;
using Sklep_Internetowy_Adrian.Models;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddRazorPages();

builder.Services.AddDbContext<ShopDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ShopDb")));

builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();


builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Admin");
});

builder.Services.AddDbContext<ShopDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ShopDb")));

builder.Services
    .AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<ShopDbContext>();

builder.Services.AddSession();


var app = builder.Build();

app.UseSession();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShopDbContext>();
    db.Database.EnsureCreated();

    if (!db.Categories.Any())
    {
        var c1 = new Category { Name = "Elektronika" };
        var c2 = new Category { Name = "Ksi¹¿ki" };
        var c3 = new Category { Name = "Gry" };

        db.Categories.AddRange(c1, c2);

        db.Products.AddRange(
            new Product { Name = "Myszka", Price = 49.99m, Stock = 20, Category = c1 },
            new Product { Name = "Klawiatura", Price = 129.99m, Stock = 10, Category = c1 },
            new Product { Name = "Monitor - Dobry", Price = 199.99m, Stock = 1, Category = c1 },
            new Product { Name = "RAM Online", Price = 29.99m, Stock = 2000, Category = c1 },
            new Product { Name = "Poradnik Jak pracowaæ i nie zrobiæ", Price = 79.00m, Stock = 15, Category = c2 },
            new Product { Name = "Ogniem i Maczug¹", Price = 79.00m, Stock = 15, Category = c2 },
            new Product { Name = "Dru¿yna Forteca 2", Price = 5.00m, Stock = 150, Category = c3 },
            new Product { Name = "Kontruderzenie 1.6", Price = 9.00m, Stock = 150, Category = c3 }
        );


        db.SaveChanges();
    }
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();


app.MapRazorPages();

app.Run();
