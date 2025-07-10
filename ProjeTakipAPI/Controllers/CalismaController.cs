using Command;
using Microsoft.AspNetCore.Mvc;
using ProjeTakipEntity;
using System.Security.Principal;

namespace ProjeTakipAPI.Controllers;
[ApiController]
[Route("[controller]")]
public class CalismaController : ControllerBase
{
    private readonly ILogger<CalismaController> _logger;
    private readonly CalismaEntity _calismaEntity;

    public CalismaController(ILogger<CalismaController> logger)
    {
        _logger = logger;
        _calismaEntity = new CalismaEntity();
       

    }
    //EKLE
    [HttpPost]
    public async Task<IActionResult> Ekle(IFormCollection form)
    {
        var dto = new CalismaDto
        {
            CalismaId = int.Parse(form["CalismaId"]),
            CalismaAd = form["CalismaAd"],
            ProjeId = int.Parse(form["ProjeId"]),
            PlanlananBaslangic = DateTime.Parse(form["PlanlananBaslangic"]),
            PlanlananBitis = DateTime.Parse(form["PlanlananBitis"]),
            GerceklesenBaslangic = DateTime.Parse(form["GerceklesenBaslangic"]),
            GerceklesenBitis = DateTime.Parse(form["GerceklesenBitis"])
        };

        var file = form.Files["Dokuman"];
        if (file != null && file.Length > 0)
        {
            var fileName = Path.GetFileName(file.FileName);
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "calisma_dokumanlari", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            dto.Dokuman = fileName; 
        }

        var mesaj = _calismaEntity.Ekle(dto);
        if (mesaj.StartsWith("hata"))
            return BadRequest(new { mesaj });

        var liste = _calismaEntity.Listele();
        return Ok(new { mesaj, liste });
    }


    //LİSTELE
    [HttpGet]
    public ActionResult<IEnumerable<CalismaDto>> Listele()
    {
        var liste = _calismaEntity.Listele();
        return Ok(liste);
    }

    //OKU

    [HttpGet("{id}")]
    public ActionResult<CalismaDto> Oku(int id)
    {
        var calisma = _calismaEntity.Oku(id);
        if (calisma == null)
            return NotFound("İŞ BULUNAMADI");
       return Ok(calisma);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Guncelle(int id, IFormCollection form)
    {
        var dto = new CalismaDto
        {
            CalismaId = id,
            CalismaAd = form["CalismaAd"],
            PlanlananBaslangic = DateTime.Parse(form["PlanlananBaslangic"]),
            PlanlananBitis = DateTime.Parse(form["PlanlananBitis"]),
            GerceklesenBaslangic = string.IsNullOrEmpty(form["GerceklesenBaslangic"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBaslangic"]),
            GerceklesenBitis = string.IsNullOrEmpty(form["GerceklesenBitis"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBitis"]),
            ProjeId = int.Parse(form["ProjeId"])
        };

        var file = form.Files["Dokuman"];
        if (file != null && file.Length > 0)
        {
            var fileName = Path.GetFileName(file.FileName);
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "dokumanlar", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            dto.Dokuman = fileName;
        }

        var mesaj = _calismaEntity.Guncelle(dto); 
        if (mesaj.StartsWith("hata"))
            return BadRequest(new { mesaj });

        var liste = _calismaEntity.Listele(); 
        return Ok(new { mesaj, liste });
    }

    //silme
    [HttpDelete("{id}")]
    public ActionResult<object> Sil(int id)
    {
        var mesaj = _calismaEntity.Sil(id);

        if (mesaj.StartsWith("hata"))
            return BadRequest(mesaj);

        var liste = _calismaEntity.Listele();
        return Ok(new { mesaj, liste });
    }




}
