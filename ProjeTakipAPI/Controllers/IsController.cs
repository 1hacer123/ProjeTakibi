using Microsoft.AspNetCore.Mvc;
using System;
using ProjeTakipEntity;
using Command;
using Command.enums;


namespace ProjeTakipAPI.Controllers;
[ApiController]
[Route("[controller]")]
public class IsController : ControllerBase
{
    private readonly ILogger<IsController> _logger;
    private readonly IsEntity _isEntity;

    public IsController(ILogger<IsController> logger)
    {
        _logger = logger;
        _isEntity = new IsEntity();
    }
    //ekle
    [HttpPost]
    public async Task<IActionResult> Ekle(IFormCollection form)
    {
        var dto = new IsDto
        {

   
            Ad = form["Ad"],
            PlanlananBaslangic = DateTime.Parse(form["PlanlananBaslangic"]),
            PlanlananBitis = DateTime.Parse(form["PlanlananBitis"]),
            GerceklesenBaslangic = DateTime.Parse(form["GerceklesenBaslangic"]),
            GerceklesenBitis = DateTime.Parse(form["GerceklesenBitis"]),
            Sure = int.Parse(form["Sure"]),
            CalismaId = int.Parse(form["CalismaId"])

        };
        var file = form.Files["Dokuman"];
        if (file != null && file.Length > 0)
        {
            var fileName = Path.GetFileName(file.FileName);
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "dokumanlar", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using(var stream =new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            dto.AnalizDokumani = fileName;
        }

            var mesaj = _isEntity.Ekle(dto);

            if (mesaj.StartsWith("hata", StringComparison.OrdinalIgnoreCase))
                return BadRequest(mesaj);

            var liste = _isEntity.Listele();
            return Ok(new { mesaj, liste });
        }



    //LİSTELE
    [HttpGet]
    public ActionResult<IEnumerable<IsDto>> Listele()
    {
        if (_isEntity == null)
        {
            Console.WriteLine("_isEntity null!");
            return StatusCode(500, "_isEntity is null");
        }

        var liste = _isEntity.Listele();
        return Ok(liste);
    }


    //OKU

    [HttpGet("{id}")]
    public ActionResult<IsDto> Oku(int id)
    {
        var isc = _isEntity.Oku(id);
        if (isc == null)
            return NotFound("İŞ BULUNAMADI");
        return Ok(isc);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Guncelle(int id, IFormCollection form)
    {
        var dto = new IsDto
        {
            IsId = id,
            Ad = form["Ad"],
            PlanlananBaslangic = DateTime.Parse(form["PlanlananBaslangic"]),
            PlanlananBitis = DateTime.Parse(form["PlanlananBitis"]),
            GerceklesenBaslangic = DateTime.Parse(form["GerceklesenBaslangic"]),
            GerceklesenBitis = DateTime.Parse(form["GerceklesenBitis"]),
            Sure = int.Parse(form["Sure"]),
            CalismaId = int.Parse(form["CalismaId"])

           


        };
        dto.TurId = Enum.Parse<isTuru>(form["TurId"].ToString());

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
            dto.AnalizDokumani = fileName;
        }

        var mesaj = _isEntity.Guncelle(dto);

        if (mesaj.StartsWith("hata"))
            return BadRequest(mesaj);

        var liste = _isEntity.Listele();
        return Ok(new { mesaj, liste });
    }

    //silme
    [HttpDelete("{id}")]
    public ActionResult<object> Sil(int id)
    {
        var mesaj = _isEntity.Sil(id);

        if (mesaj.StartsWith("hata"))
            return BadRequest(mesaj);

        var liste = _isEntity.Listele();
        return Ok(new { mesaj, liste });
    }


}
