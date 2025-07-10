using Command;
using Microsoft.AspNetCore.Mvc;
using ProjeTakipEntity;

namespace ProjeTakipAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class KullaniciController : ControllerBase
{
    private readonly KullaniciEntity _kullaniciEntity;

    public KullaniciController()
    {
        _kullaniciEntity = new KullaniciEntity();
    }

    // GİRİŞ
    [HttpPost("Giris")]
    public ActionResult<KullaniciLoginResultDto> GirisYap([FromBody] KullaniciGirisDto dto)
    {
        var sonuc = _kullaniciEntity.Giris(dto);

        if (!sonuc.BasariliMi)
            return Unauthorized(sonuc);

        return Ok(sonuc);
    }

    // EKLE
    [HttpPost]
    public IActionResult Ekle([FromBody] KullaniciDto dto)
    {
        var mesaj = _kullaniciEntity.Ekle(dto);
        if (mesaj.StartsWith("Hata"))
            return BadRequest(new { mesaj });

        var liste = _kullaniciEntity.Listele();
        return Ok(new { mesaj, liste });
    }

    // GÜNCELLE
    [HttpPut("{id}")]
    public IActionResult Guncelle(int id, [FromBody] KullaniciDto dto)
    {
        dto.KullaniciId = id;
        var mesaj = _kullaniciEntity.Guncelle(dto);

        if (mesaj.StartsWith("Hata"))
            return BadRequest(new { mesaj });

        var liste = _kullaniciEntity.Listele();
        return Ok(new { mesaj, liste });
    }

    // SİL
    [HttpDelete("{id}")]
    public IActionResult Sil(int id)
    {
        var mesaj = _kullaniciEntity.Sil(id);

        if (mesaj.StartsWith("Hata"))
            return BadRequest(new { mesaj });

        var liste = _kullaniciEntity.Listele();
        return Ok(new { mesaj, liste });
    }

    // LİSTELE
    [HttpGet]
    public ActionResult<IEnumerable<KullaniciDto>> Listele()
    {
        var liste = _kullaniciEntity.Listele();
        return Ok(liste);
    }
}
