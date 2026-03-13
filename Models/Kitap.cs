using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Kitaplar")]
public class Kitap
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Kitap adı en az 2 karakter olmalıdır.")]
    public string Ad { get; set; } = null!;

    [StringLength(150, MinimumLength = 2, ErrorMessage = "Yazar adı en az 2 karakter olmalıdır.")]
    public string? Yazar { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "Sayfa sayısı en az 1 olmalıdır.")]
    public int SayfaSayisi { get; set; }

    [StringLength(100)] 
    public string? Yayinevi { get; set; } = null!;
            
    public int KategoriId { get; set; }

    [ForeignKey("KategoriId")]
    public Kategori? Kategori { get; set; } = null!;
}