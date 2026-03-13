using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Kategori
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Ad { get; set; } = null!;

    public ICollection<Kitap>? Kitaplar { get; set; } = null!;
}