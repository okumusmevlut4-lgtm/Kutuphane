using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// JSON ve Controller Ayarları
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options => {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // C# property isimlerini korur veya camelCase için JsonNamingPolicy.CamelCase;
    });

// CORS Politikası: Flutter'ın sabit portuna izin veriyoruz
builder.Services.AddCors(options => {
    options.AddPolicy("OzelApiIzni", policy => {
        policy.WithOrigins("http://localhost:46773") // Flutter portu
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// SIRALAMA KRİTİK: Routing'den sonra, Auth'dan önce
app.UseCors("OzelApiIzni"); 

app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();