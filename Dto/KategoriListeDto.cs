namespace Application.DTOs.Kategori;

public class KategoriListeDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = null!;
    
    // Opsiyonel: Eğer kategoride kaç kitap olduğunu göstermek isterseniz
    // public int KitapSayisi { get; set; } 
}