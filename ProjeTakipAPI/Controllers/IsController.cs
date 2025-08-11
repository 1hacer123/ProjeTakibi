using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using ProjeTakipEntity;
using Command;
using Command.enums;
using System.Security.Claims;

namespace ProjeTakipAPI.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize] 
public class IsController : ControllerBase
{
    private readonly ILogger<IsController> _logger;
    private readonly IsEntity _isEntity;

    public IsController(ILogger<IsController> logger)
    {
        _logger = logger;
        _isEntity = new IsEntity();
    }

    // EKLE
    [HttpPost]
    public async Task<IActionResult> Ekle(IFormCollection form)
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var dto = new IsDto
            {
                Ad = form["Ad"],
                PlanlananBaslangic = DateTime.Parse(form["PlanlananBaslangic"]),
                PlanlananBitis = DateTime.Parse(form["PlanlananBitis"]),
                GerceklesenBaslangic = string.IsNullOrEmpty(form["GerceklesenBaslangic"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBaslangic"]),
                GerceklesenBitis = string.IsNullOrEmpty(form["GerceklesenBitis"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBitis"]),
                Sure = int.Parse(form["Sure"]),
                CalismaId = int.Parse(form["CalismaId"]),
                KisiId = int.Parse(form["KisiId"])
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
                dto.AnalizDokumani = fileName;
            }

            var mesaj = _isEntity.Ekle(dto);

            if (mesaj.StartsWith("hata", StringComparison.OrdinalIgnoreCase))
                return BadRequest(mesaj);

            var liste = _isEntity.Listele();
            return Ok(new { mesaj, liste });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İş ekleme hatası");
            return BadRequest(new { mesaj = "İş ekleme sırasında hata oluştu: " + ex.Message });
        }
    }


    // LİSTELEme işlemi
    [HttpGet]
    public ActionResult<IEnumerable<IsDto>> Listele()
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            _logger.LogInformation($"İş listesi istendi - KullaniciId: {kullaniciId}, RolId: {rolId}");

            if (string.IsNullOrEmpty(kullaniciId) || string.IsNullOrEmpty(rolId))
            {
                _logger.LogWarning("Kullanıcı bilgileri eksik");
                return BadRequest("Kullanıcı bilgileri eksik");
            }

            int kisiId = int.Parse(kullaniciId);
            int rolIdInt = int.Parse(rolId);

            if (_isEntity == null)
            {
                Console.WriteLine("_isEntity null!");
                return StatusCode(500, "_isEntity is null");
            }

            var tumIsler = _isEntity.Listele();

            // Admin herkesin işini görür
            if (rolIdInt == 2)
            {
                return Ok(tumIsler);
            }
            // Proje Yöneticisi herkesin işini görebilir
            else if (rolIdInt == 0)
            {
                return Ok(tumIsler);
            }
            // Yazılımcı ve İş Analisti sadece kendi işlerini getir
            else if (rolIdInt == 1 || rolIdInt == 3)
            {
                var kullaniciIsleri = tumIsler.Where(i => i.KisiId == kisiId).ToList();
                return Ok(kullaniciIsleri);
            }
            else
            {
                return Ok(new List<IsDto>());
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İş listesi getirme hatası");
            return BadRequest(new { mesaj = "İş listesi alınırken hata oluştu: " + ex.Message });
        }
    }

    // OKU - Rol bazlı erişim kontrolü
    [HttpGet("{id}")]
    public ActionResult<IsDto> Oku(int id)
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var isc = _isEntity.Oku(id);
            if (isc == null)
                return NotFound("İŞ BULUNAMADI");

            int kisiId = int.Parse(kullaniciId);
            int rolIdInt = int.Parse(rolId);

            // Admin (RolId = 2) tüm işleri görebilir
            if (rolIdInt == 2)
            {
                return Ok(isc);
            }
            // Proje Yöneticisi (RolId = 0) herkesin işlerini görebilir
            else if (rolIdInt == 0)
            {
                return Ok(isc);
            }
            // Yazılımcı (RolId = 1) ve İş Analisti (RolId = 3) sadece kendi işlerini görebilir
            else if (rolIdInt == 1 || rolIdInt == 3)
            {
                if (isc.KisiId != kisiId)
                {
                    _logger.LogWarning($"Yetkisiz iş okuma denemesi - KullaniciId: {kullaniciId}, IsId: {id}");
                    return Forbid("Bu işi görüntüleme yetkiniz yok");
                }
                return Ok(isc);
            }
            else
            {
                return Forbid("Bu işi görüntüleme yetkiniz yok");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İş okuma hatası");
            return BadRequest(new { mesaj = "İş okunurken hata oluştu: " + ex.Message });
        }
    }

    // GÜNCELLE İŞLEMİ
    [HttpPut("{id}")]
    public async Task<IActionResult> Guncelle(int id, IFormCollection form)
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            var dto = new IsDto
            {
                IsId = id,
                Ad = form["Ad"],
                PlanlananBaslangic = DateTime.Parse(form["PlanlananBaslangic"]),
                PlanlananBitis = DateTime.Parse(form["PlanlananBitis"]),
                GerceklesenBaslangic = string.IsNullOrEmpty(form["GerceklesenBaslangic"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBaslangic"]),
                GerceklesenBitis = string.IsNullOrEmpty(form["GerceklesenBitis"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBitis"]),
                Sure = int.Parse(form["Sure"]),
                CalismaId = int.Parse(form["CalismaId"]),
                KisiId = int.Parse(form["KisiId"])
            };

            if (!string.IsNullOrEmpty(form["TurId"]))
            {
                dto.TurId = Enum.Parse<isTuru>(form["TurId"].ToString());
            }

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
        catch (Exception ex)
        {
            _logger.LogError(ex, "İş güncelleme hatası");
            return BadRequest(new { mesaj = "İş güncelleme sırasında hata oluştu: " + ex.Message });
        }
    }

    //SİLME İŞLEMİ
    [HttpDelete("{id}")]
    public ActionResult<object> Sil(int id)
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var mesaj = _isEntity.Sil(id);

            if (mesaj.StartsWith("hata"))
                return BadRequest(mesaj);

            var liste = _isEntity.Listele();
            return Ok(new { mesaj, liste });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İş silme hatası");
            return BadRequest(new { mesaj = "İş silinirken hata oluştu: " + ex.Message });
        }
    }
    ////çalışma listeledeki iş detayalar şçin
    //[HttpGet("calisma/{calismaId}/isler")]
    //public ActionResult<IEnumerable<IsDto>> CalismayaAitIsler(long calismaId)
    //{
    //    try
    //    {
    //       // Tüm işleri getir
    //       var tumIsler = _isEntity.Listele();

    //        //Sadece ilgili çalışmanın işleri
    //        var ilgiliIsler = tumIsler.Where(i => i.CalismaId == calismaId).ToList();

    //        return Ok(ilgiliIsler);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex, "İşler getirilirken hata oluştu");
    //        return BadRequest(new { mesaj = "İşler getirilirken hata: " + ex.Message });
    //    }
    //}

}

