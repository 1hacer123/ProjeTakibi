using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using ProjeTakipEntity;
using Command;
using System.Security.Claims;

namespace ProjeTakipAPI.Controllers;
[ApiController]
[Route("[controller]")]
[Authorize] 
public class ProjeController : ControllerBase
{
    private readonly ILogger<ProjeController> _logger;
    private readonly ProjeEntity _projeEntity;

    public ProjeController(ILogger<ProjeController> logger)
    {
        _logger = logger;
        _projeEntity = new ProjeEntity();
    }

    [HttpPost]
    public async Task<IActionResult> Ekle(IFormCollection form)
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (rolId != "0" && rolId != "2")
            {
                _logger.LogWarning($"Yetkisiz proje ekleme denemesi - KullaniciId: {kullaniciId}, RolId: {rolId}");

                return Unauthorized(new { mesaj = "Proje güncelleme yetkiniz yok. Sadece Proje Yöneticisi ve Teknik güncelleyebilir." });
            }

            var dto = new ProjeDto
            {
                IsOnceligi = form["IsOnceligi"],
                ProjeYoneticisiId = int.Parse(form["ProjeYoneticisiId"]),
                PlanlananBaslangic = DateTime.Parse(form["PlanlananBaslangic"]),
                PlanlananBitis = DateTime.Parse(form["PlanlananBitis"]),
                GerceklesenBaslangic = string.IsNullOrEmpty(form["GerceklesenBaslangic"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBaslangic"]),
                GerceklesenBitis = string.IsNullOrEmpty(form["GerceklesenBitis"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBitis"]),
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

            var mesaj = _projeEntity.Ekle(dto, int.Parse(kullaniciId));
            if (mesaj.StartsWith("hata"))
                return BadRequest(new { mesaj });

            var liste = _projeEntity.Listele();
            return Ok(new { mesaj, liste });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Proje ekleme hatası");
            return BadRequest(new { mesaj = "Proje ekleme sırasında hata oluştu: " + ex.Message });
        }
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Guncelle(int id, IFormCollection form)
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (rolId != "0" && rolId != "2")
            {
                _logger.LogWarning($"Yetkisiz proje güncelleme denemesi - KullaniciId: {kullaniciId}, RolId: {rolId}, ProjeId: {id}");
                return Unauthorized(new { mesaj = "Proje güncelleme yetkiniz yok. Sadece Proje Yöneticisi ve Teknik güncelleyebilir." });
            }

            var dto = new ProjeDto
            {
                ProjeId = id,
                ProjeYoneticisiId = int.Parse(form["ProjeYoneticisiId"]),
                IsOnceligi = form["IsOnceligi"],
                PlanlananBaslangic = DateTime.Parse(form["PlanlananBaslangic"]),
                PlanlananBitis = DateTime.Parse(form["PlanlananBitis"]),
                GerceklesenBaslangic = string.IsNullOrEmpty(form["GerceklesenBaslangic"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBaslangic"]),
                GerceklesenBitis = string.IsNullOrEmpty(form["GerceklesenBitis"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBitis"]),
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

            // entitye kulanıcı İD ile gönderme
            var mesaj = _projeEntity.Guncelle(dto, int.Parse(kullaniciId));
            if (mesaj.StartsWith("hata"))
                return BadRequest(new { mesaj });

            var liste = _projeEntity.Listele();
            return Ok(new { mesaj, liste });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Proje güncelleme hatası");
            return BadRequest(new { mesaj = "Proje güncelleme sırasında hata oluştu: " + ex.Message });
        }
    }


    [HttpGet]
    public ActionResult<IEnumerable<ProjeDto>> Listele()
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            _logger.LogInformation($"Proje listesi istendi - KullaniciId: {kullaniciId}, RolId: {rolId}");

            if (string.IsNullOrEmpty(kullaniciId) || string.IsNullOrEmpty(rolId))
            {
                _logger.LogWarning("Kullanıcı bilgileri eksik");
                return BadRequest("Kullanıcı bilgileri eksik");
            }

            int kisiId = int.Parse(kullaniciId);
            int rolIdInt = int.Parse(rolId);

            var projeler = _projeEntity.KisiyeGoreListele(kisiId, rolIdInt);
            return Ok(projeler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Proje listesi getirme hatası");
            return BadRequest(new { mesaj = "Proje listesi alınırken hata oluştu: " + ex.Message });
        }
    }

    [HttpGet("{id}")]
    public ActionResult<ProjeDto> Oku(int id)
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var proje = _projeEntity.Oku(id);
            if (proje == null)
                return NotFound("PROJE BULUNAMADI");

            int kisiId = int.Parse(kullaniciId);
            int rolIdInt = int.Parse(rolId);

            if (rolIdInt == 2)
            {
                return Ok(proje);
            }
            else if (rolIdInt == 0)
            {
                if (proje.ProjeYoneticisiId == kisiId)
                {
                    return Ok(proje);
                }
                else
                {
                    return Forbid("Bu projeyi görüntüleme yetkiniz yok");
                }
            }
            // Yazılımcı (RolId = 1) ve İş Analisti (RolId = 3) 
            // sadece katkı sağladıkları projeleri görebilir
            else if (rolIdInt == 1 || rolIdInt == 3)
            {
                //sp ile kişi projeye iş eklemiş mi kontrol et
                var kullaniciProjeler = _projeEntity.KisiyeGoreListele(kisiId, rolIdInt);
                var projeVarMi = kullaniciProjeler.Any(p => p.ProjeId == id);

                if (projeVarMi)
                {
                    return Ok(proje);
                }
                else
                {
                    return Forbid("Bu projeyi görüntüleme yetkiniz yok");
                }
            }
            else
            {
                return Forbid("Bu projeyi görüntüleme yetkiniz yok");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Proje okuma hatası");
            return BadRequest(new { mesaj = "Proje okunurken hata oluştu: " + ex.Message });
        }
    }


    [HttpDelete("{id}")]
    public ActionResult<object> Sil(int id)
    {

        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            //yetkilendirme
            if (rolId != "0" && rolId != "2")
            {
                _logger.LogWarning($"Yetkisiz proje güncelleme denemesi - KullaniciId: {kullaniciId}, RolId: {rolId}, ProjeId: {id}");
                return Unauthorized(new { mesaj = "Proje güncelleme yetkiniz yok. Sadece Proje Yöneticisi ve Teknik güncelleyebilir." });
            }
            var mesaj = _projeEntity.Sil(id, int.Parse(kullaniciId));
            if (mesaj.StartsWith("hata"))
                return BadRequest(mesaj);

            var liste = _projeEntity.Listele();
            return Ok(new { mesaj, liste });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Proje silme hatası");
            return BadRequest(new { mesaj = "Proje silinirken hata oluştu: " + ex.Message });
        }
    }

    // kişiye göre listeleme sp kulalnılarak
    [HttpGet("projelerim")]
    public IActionResult Projelerim()
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(kullaniciId) || string.IsNullOrEmpty(rolId))
            {
                return BadRequest("Kullanıcı bilgileri eksik");
            }

            int kisiId = int.Parse(kullaniciId);
            int rolIdInt = int.Parse(rolId);

            Console.WriteLine($"Projelerim çağrıldı. KisiId: {kisiId}, RolId:{rolIdInt}");

            var projeler = _projeEntity.KisiyeGoreListele(kisiId, rolIdInt);// sp çağrıldı
            
            return Ok(projeler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Projelerim hatası");
            return BadRequest(new { mesaj = "Projelerim alınırken hata oluştu: " + ex.Message });
        }
    }
}

