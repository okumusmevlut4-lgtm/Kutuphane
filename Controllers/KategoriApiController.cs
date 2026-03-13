using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using Application.DTOs.Kategori;

[ApiController]
[Route("api/[controller]")]
[EnableCors("OzelApiIzni")]
public class KategorilerController : ControllerBase
{
    private readonly AppDbContext _context;
    public KategorilerController(AppDbContext context) => _context = context;

    [HttpGet]
    public IActionResult GetAll() {
        var liste = _context.Kategoriler.Select(k => new KategoriListeDto { 
            Id = k.Id, 
            Ad = k.Ad 
        }).ToList();
        return Ok(liste);
    }

    [HttpPost]
    public IActionResult Create([FromBody] KategoriKayitDto dto) {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var yeni = new Kategori { Ad = dto.Ad };
        _context.Kategoriler.Add(yeni);
        _context.SaveChanges();
        return Ok(yeni);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id) {
        var veri = _context.Kategoriler.Find(id);
        if (veri == null) return NotFound();
        _context.Kategoriler.Remove(veri);
        _context.SaveChanges();
        return Ok();
    }
}