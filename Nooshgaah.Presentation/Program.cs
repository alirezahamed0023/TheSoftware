using Microsoft.EntityFrameworkCore;
using Nooshgaah.DAL;
using Nooshgaah.Domain.Entities;
using Nooshgaah.Presentation.IoC;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("Nooshgaah.DAL")
    )
);

builder.Services.AddApplicationServices(builder.Configuration);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // مدت اعتبار
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


#region 
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Database.CanConnect())
    {
        db.Database.Migrate();
    }

    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product("قهوه اسپرسو کلاسیک", 120_000)
            {
                ImageUrl = "/images/food/collect-1.jpg",
            },
            new Product("لاته خامه‌ای", 145_000)
            {
                Title = "لاته خامه‌ای",
                Price = 145_000,
                ImageUrl = "/images/food/collect-2.jpg",
            },
            new Product("موکا شکلاتی", 160_000)
            {
                Title = "موکا شکلاتی",
                Price = 160_000,
                ImageUrl = "/images/food/collect-3.jpg",
            }
        );

        db.SaveChanges();
    }
}
#endregion

app.Run();
