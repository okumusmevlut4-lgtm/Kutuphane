using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Kategori;

public class KategoriKayitDto
{
    // Güncelleme ve Silme işlemleri için Id gereklidir. 
    // Ekleme (Create) işleminde bu alan 0 veya null gönderilir.
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı alanı boş geçilemez.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Kategori adı 2 ile 100 karakter arasında olmalıdır.")]
    public string Ad { get; set; } = null!;
}