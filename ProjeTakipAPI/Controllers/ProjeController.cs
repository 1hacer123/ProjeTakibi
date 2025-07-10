using Microsoft.AspNetCore.Mvc;
using System;
using ProjeTakipEntity;
using Command;
using System.Security.Principal;

namespace ProjeTakipAPI.Controllers;
[ApiController]
[Route("[controller]")]
public class ProjeController : ControllerBase
{
    private readonly ILogger<ProjeController> _logger;
    private readonly ProjeEntity _projeEntity;

    public ProjeController(ILogger<ProjeController> logger)
    {
        _logger = logger;
        _projeEntity = new ProjeEntity();
    }
    //ekle
    [HttpPost]
    public async Task<IActionResult> Ekle(IFormCollection form)
    {
        var dto = new ProjeDto
        {
            IsOnceligi = form["IsOnceligi"],
            KisiId = int.Parse(form["KisiId"]),
            PlanlananBaslangic = DateTime.Parse(form["PlanlananBaslangic"]),
            PlanlananBitis = DateTime.Parse(form["PlanlananBitis"]),
            GerceklesenBaslangic = DateTime.Parse(form["GerceklesenBaslangic"]),
            GerceklesenBitis = DateTime.Parse(form["GerceklesenBitis"]),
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

        var mesaj = _projeEntity.Ekle(dto);
        if (mesaj.StartsWith("hata"))
            return BadRequest(new {mesaj});

        var liste = _projeEntity.Listele();
        return Ok(new { mesaj, liste });
    }

    //GÜNCELLE
    [HttpPut("{id}")]
    public async Task<IActionResult> Guncelle(int id, IFormCollection form)
    {
        var dto = new ProjeDto
        {
            ProjeId = id,
            KisiId = int.Parse(form["KisiId"]),

            IsOnceligi = form["IsOnceligi"],
            PlanlananBaslangic = DateTime.Parse(form["PlanlananBaslangic"]),
            PlanlananBitis = DateTime.Parse(form["PlanlananBitis"]),
            GerceklesenBaslangic = DateTime.Parse(form["GerceklesenBaslangic"]),
            GerceklesenBitis = DateTime.Parse(form["GerceklesenBitis"]),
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
        var mesaj = _projeEntity.Guncelle(dto);
        if (mesaj.StartsWith("hata"))
            return BadRequest(new { mesaj });

        var liste = _projeEntity.Listele();
        return Ok(new { mesaj, liste });

    }

    //LİSTELE
    [HttpGet]
    public ActionResult<IEnumerable<ProjeDto>> Listele()
    {
        var liste = _projeEntity.Listele();
        return Ok(liste);
    }

    //OKU

    [HttpGet("{id}")]
    public ActionResult<ProjeDto> Oku(int id)
    {
        var proje = _projeEntity.Oku(id);
        if (proje == null)
            return NotFound("İŞ BULUNAMADI");
        return Ok(proje);
    }

    //silme
    [HttpDelete("{id}")]
    public ActionResult<object> Sil(int id)
    {
        var mesaj = _projeEntity.Sil(id);

        if (mesaj.StartsWith("hata"))
            return BadRequest(mesaj);

        var liste = _projeEntity.Listele();
        return Ok(new { mesaj, liste });
    }




}
