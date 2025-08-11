using Command;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ProjeTakipEntity;
using System.Security.Claims;

namespace ProjeTakipAPI.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize] 
public class CalismaController : ControllerBase
{
    private readonly ILogger<CalismaController> _logger;
    private readonly CalismaEntity _calismaEntity;

    public CalismaController(ILogger<CalismaController> logger)
    {
        _logger = logger;
        _calismaEntity = new CalismaEntity();
    }

    // EKLE 
    [HttpPost]
    public async Task<IActionResult> Ekle(IFormCollection form)
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Yetkilendirme kontrolü 
            if (rolId != "2" ||rolId!="0") // Admin ve yönetiici konrolü
            {
                _logger.LogWarning($"Yetkisiz çalışma ekleme denemesi - KullaniciId: {kullaniciId}, RolId: {rolId}");
                return Forbid("Çalışma ekleme yetkiniz yok");
            }

            var dto = new CalismaDto
            {
                CalismaAd = form["CalismaAd"],
                ProjeId = int.Parse(form["ProjeId"]),
                PlanlananBaslangic = DateTime.Parse(form["PlanlananBaslangic"]),
                PlanlananBitis = DateTime.Parse(form["PlanlananBitis"]),
                GerceklesenBaslangic = string.IsNullOrEmpty(form["GerceklesenBaslangic"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBaslangic"]),
                GerceklesenBitis = string.IsNullOrEmpty(form["GerceklesenBitis"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBitis"])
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

            var mesaj = _calismaEntity.Ekle(dto);

            if (mesaj.StartsWith("hata", StringComparison.OrdinalIgnoreCase))
                return BadRequest(mesaj);

            var liste = _calismaEntity.Listele();
            return Ok(new { mesaj, liste });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Çalışma ekleme hatası");
            return BadRequest(new { mesaj = "Çalışma ekleme sırasında hata oluştu: " + ex.Message });
        }
    }

    // LİSTELE (düzenlenecek)
    [HttpGet]
    public ActionResult<IEnumerable<CalismaDto>> Listele()
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            _logger.LogInformation($"Çalışma listesi istendi - KullaniciId: {kullaniciId}, RolId: {rolId}");

            if (string.IsNullOrEmpty(kullaniciId) || string.IsNullOrEmpty(rolId))
            {
                _logger.LogWarning("Kullanıcı bilgileri eksik");
                return BadRequest("Kullanıcı bilgileri eksik");
            }

            int kisiId = int.Parse(kullaniciId);
            int rolIdInt = int.Parse(rolId);

            if (_calismaEntity == null)
            {
                Console.WriteLine("_calismaEntity null!");
                return StatusCode(500, "_calismaEntity is null");
            }

            var tumCalismalar = _calismaEntity.Listele();

            // Admin (RolId = 2) ise tüm çalışmaları getir
            if (rolIdInt == 2)
            {
                return Ok(tumCalismalar);
            }
            // Proje Yöneticisi (RolId = 0) ise herkesin çalışmalarını görebilir
            else if (rolIdInt == 0)
            {
                return Ok(tumCalismalar);
            }
            // Yazılımcı (RolId = 1) ve İş Analisti (RolId = 3) için 
            // sadece kendi işlerinin bulunduğu çalışmaları getir
            else if (rolIdInt == 1 || rolIdInt == 3)
            {

                return Ok(tumCalismalar);
            }
            else
            {
                return Ok(new List<CalismaDto>());
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Çalışma listesi getirme hatası");
            return BadRequest(new { mesaj = "Çalışma listesi alınırken hata oluştu: " + ex.Message });
        }
    }
    // OKU DÜZENLENECEK
    [HttpGet("{id}")]
    public ActionResult<CalismaDto> Oku(int id)
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var calisma = _calismaEntity.Oku(id);
            if (calisma == null)
                return NotFound("ÇALIŞMA BULUNAMADI");

            int kisiId = int.Parse(kullaniciId);
            int rolIdInt = int.Parse(rolId);

            // Admin (RolId = 2) tüm çalışmaları görebilir
            if (rolIdInt == 2)
            {
                return Ok(calisma);
            }
            // Proje Yöneticisi (RolId = 0) herkesin çalışmalarını görebilir
            else if (rolIdInt == 0)
            {
                return Ok(calisma);
            }
            // Yazılımcı (RolId = 1) ve İş Analisti (RolId = 3) sadece kendi işlerinin
            // bulunduğu çalışmaları görebilir
            else if (rolIdInt == 1 || rolIdInt == 3)
            {
                
                return Ok(calisma);
            }
            else
            {
                return Forbid("Bu çalışmayı görüntüleme yetkiniz yok");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Çalışma okuma hatası");
            return BadRequest(new { mesaj = "Çalışma okunurken hata oluştu: " + ex.Message });
        }
    }

    // GÜNCELLE
   [HttpPut("{id}")]
    public async Task<IActionResult> Guncelle(int id, IFormCollection form)
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Yetkilendirme kontrolü - Sadece Admin (RolId = 2) güncelleyebilir
            if (rolId != "2") // Admin değilse
            {
                _logger.LogWarning($"Yetkisiz çalışma güncelleme denemesi - KullaniciId: {kullaniciId}, RolId: {rolId}, CalismaId: {id}");
                return Forbid("Çalışma güncelleme yetkiniz yok");
            }

            var dto = new CalismaDto
            {
                CalismaId = id,
                CalismaAd = form["CalismaAd"],
                ProjeId = int.Parse(form["ProjeId"]),
                PlanlananBaslangic = DateTime.Parse(form["PlanlananBaslangic"]),
                PlanlananBitis = DateTime.Parse(form["PlanlananBitis"]),
                GerceklesenBaslangic = string.IsNullOrEmpty(form["GerceklesenBaslangic"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBaslangic"]),
                GerceklesenBitis = string.IsNullOrEmpty(form["GerceklesenBitis"]) ? (DateTime?)null : DateTime.Parse(form["GerceklesenBitis"])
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
                return BadRequest(mesaj);

            var liste = _calismaEntity.Listele();
            return Ok(new { mesaj, liste });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Çalışma güncelleme hatası");
            return BadRequest(new { mesaj = "Çalışma güncelleme sırasında hata oluştu: " + ex.Message });
        }
    }

    // SİL
    [HttpDelete("{id}")]
    public ActionResult<object> Sil(int id)
    {
        try
        {
            var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
            var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            //yetkilendirme
            if (rolId != "2"|| rolId!="0") // admin ve yöentici değilse
            {
                //hata kotnrolü
                _logger.LogWarning($"Yetkisiz çalışma silme denemesi - KullaniciId: {kullaniciId}, RolId: {rolId}, CalismaId: {id}");
                return Forbid("Çalışma silme yetkiniz yok");
            }

            var mesaj = _calismaEntity.Sil(id);

            if (mesaj.StartsWith("hata"))
                return BadRequest(mesaj);

            var liste = _calismaEntity.Listele();
            return Ok(new { mesaj, liste });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Çsilme hatası");
            return BadRequest(new { mesaj = "Çalışma silinirken hata oluştu: " + ex.Message });
        }
    }
}

