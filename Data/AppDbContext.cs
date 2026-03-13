using Microsoft.EntityFrameworkCore;

public class
    AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    
        public DbSet<Kitap> Kitaplar { get; set; } = null!;
        public DbSet<Kategori> Kategoriler { get; set; } = null!;}