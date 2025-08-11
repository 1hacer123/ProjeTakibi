using Command;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using ProjeTakipEntity;
using System.Security.Claims;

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

    // TEK AŞAMALI GİRİŞ (2FA KALDIRILDI)
    [HttpPost("Giris")]
    public async Task<IActionResult> GirisYap([FromBody] KullaniciGirisDto dto)
    {
        // Önce var olan oturumu kapat
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        var sonuc = _kullaniciEntity.Giris(dto);
        if (!sonuc.BasariliMi)
        {
            return Unauthorized(new
            {
                basariliMi = false,
                mesaj = "Kullanıcı adı veya şifre hatalı"
            });
        }

        // Doğrudan cookie oluştur
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, sonuc.KullaniciId.ToString()),
            new Claim("TcNo", dto.TcNo),
            new Claim(ClaimTypes.Role, sonuc.RolId.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return Ok(new
        {
            basariliMi = true,
            mesaj = "Giriş başarılı",
            kullaniciId = sonuc.KullaniciId,
            rolId = sonuc.RolId
        });
    }

    // ÇIKIŞ
    [HttpPost("Cikis")]
    [Authorize]
    public async Task<IActionResult> CikisYap()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { mesaj = "Başarıyla çıkış yapıldı" });
    }

    // MEVCUT KULLANICI BİLGİLERİ
    [HttpGet("Current")]
    [Authorize]
    public IActionResult GetCurrentUser()
    {
        var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var rolId = User.FindFirst(ClaimTypes.Role)?.Value;

        return Ok(new
        {
            kullaniciId = kullaniciId,
            rolId = rolId,
            kullaniciAdi = User.Identity.Name,
            email = User.FindFirst(ClaimTypes.Email)?.Value,
            isAuthenticated = User.Identity.IsAuthenticated
        });
    }

    [HttpGet("{id}")]
    [Authorize]
    public ActionResult<KullaniciDto> GetKullanici(int id)
    {
        var kullanici = _kullaniciEntity.GetById(id);
        if (kullanici == null)
            return NotFound(new { mesaj = "Kullanıcı bulunamadı" });
        return Ok(kullanici);
    }

    [HttpPost]
    [Authorize]
    public IActionResult Ekle([FromBody] KullaniciDto dto)
    {
        var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
        if (rolId != "1")
        {
            return Forbid("Bu işlem için yetkiniz yok");
        }

        var mesaj = _kullaniciEntity.Ekle(dto);
        if (mesaj.StartsWith("Hata"))
            return BadRequest(new { mesaj });

        var liste = _kullaniciEntity.Listele();
        return Ok(new { mesaj, liste });
    }

    [HttpPut("{id}")]
    [Authorize]
    public IActionResult Guncelle(int id, [FromBody] KullaniciDto dto)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var rolId = User.FindFirst(ClaimTypes.Role)?.Value;

        if (currentUserId != id.ToString() && rolId != "1")
        {
            return Forbid("Bu işlem için yetkiniz yok");
        }

        dto.KullaniciId = id;
        var mesaj = _kullaniciEntity.Guncelle(dto);
        if (mesaj.StartsWith("Hata"))
            return BadRequest(new { mesaj });

        var liste = _kullaniciEntity.Listele();
        return Ok(new { mesaj, liste });
    }

    [HttpDelete("{id}")]
    [Authorize]
    public IActionResult Sil(int id)
    {
        var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
        if (rolId != "1")
        {
            return Forbid("Bu işlem için yetkiniz yok");
        }

        var mesaj = _kullaniciEntity.Sil(id);
        if (mesaj.StartsWith("Hata"))
            return BadRequest(new { mesaj });

        var liste = _kullaniciEntity.Listele();
        return Ok(new { mesaj, liste });
    }

    [HttpGet]
    [Authorize]
    public ActionResult<IEnumerable<KullaniciDto>> Listele()
    {
        var liste = _kullaniciEntity.Listele();
        return Ok(liste);
    }
}







//using Command;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Authorization;
//using ProjeTakipEntity;
//using System.Security.Claims;

//namespace ProjeTakipAPI.Controllers;

//[ApiController]
//[Route("[controller]")]
//public class KullaniciController : ControllerBase
//{
//    private readonly KullaniciEntity _kullaniciEntity;

//    public KullaniciController()
//    {
//        _kullaniciEntity = new KullaniciEntity();
//    }


//    [HttpPost("Giris")]
//    public IActionResult girisYap([FromBody] KullaniciGirisDto dto)
//    {
//        try
//        {
//            // Önce kullanıcı bilgilerini kontrol et
//            var sonuc = _kullaniciEntity.Giris(dto);
//            if (!sonuc.BasariliMi)
//            {
//                return Unauthorized(new
//                {
//                    basariliMi = false,
//                    mesaj = "Kullanıcı adı veya şifre hatalı"
//                });
//            }

//            // Kullanıcı bilgileri doğruysa doğrulama kodu oluştur
//            var dogrulamaKodu = new Random().Next(100000, 999999).ToString();

//            // Kodu geçici olarak sakla
//            KodHavuzu.Kodlar[dto.TcNo] = dogrulamaKodu;

//            Console.WriteLine($"Kullanıcı {dto.TcNo} için doğrulama kodu: {dogrulamaKodu}");

//            return Ok(new
//            {
//                kodGonderildi = true,
//                mesaj = "Doğrulama kodu gönderildi",
//                basariliMi = true
//            });
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Giriş hatası: {ex.Message}");
//            return BadRequest(new
//            {
//                basariliMi = false,
//                mesaj = "Sistem hatası oluştu"
//            });
//        }
//    }

//    [HttpPost("Dogrula")]
//    public async Task<IActionResult> KoduDogrula([FromBody] KodDogrulamaDto dto)
//    {
//        try
//        {
//            // Kodu kontrol et
//            if (!KodHavuzu.Kodlar.TryGetValue(dto.TcNo, out var kod) || kod != dto.Kod)
//            {
//                return Unauthorized(new
//                {
//                    basariliMi = false,
//                    mesaj = "Kod hatalı veya süresi doldu."
//                });
//            }

//            // Kullanıcı bilgilerini tekrar kontrol et
//            var sonuc = _kullaniciEntity.Giris(new KullaniciGirisDto { TcNo = dto.TcNo, Sifre = dto.Sifre });
//            if (!sonuc.BasariliMi)
//            {
//                return Unauthorized(new
//                {
//                    basariliMi = false,
//                    mesaj = "Giriş bilgileri geçersiz."
//                });
//            }

//            // Cookie oluştur
//            var claims = new List<Claim>
//            {
//                new Claim(ClaimTypes.NameIdentifier, sonuc.KullaniciId.ToString()),
//                new Claim("TcNo", dto.TcNo),
//                new Claim(ClaimTypes.Role, sonuc.RolId.ToString())
//            };

//            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
//            var principal = new ClaimsPrincipal(identity);
//            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

//            // Kodu sil
//            KodHavuzu.Kodlar.Remove(dto.TcNo);

//            return Ok(new
//            {
//                basariliMi = true,
//                mesaj = "Doğrulama başarılı",
//                kullaniciId = sonuc.KullaniciId,
//                rolId = sonuc.RolId
//            });
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Doğrulama hatası: {ex.Message}");
//            return BadRequest(new
//            {
//                basariliMi = false,
//                mesaj = "Sistem hatası oluştu"
//            });
//        }
//    }

//    public static class KodHavuzu
//    {
//        public static Dictionary<string, string> Kodlar = new Dictionary<string, string>();
//    }
//    // ÇIKIŞ
//    [HttpPost("Cikis")]
//    [Authorize]
//    public async Task<IActionResult> CikisYap()
//    {
//        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
//        return Ok(new { mesaj = "Başarıyla çıkış yapıldı" });
//    }

//    //MEVCUT KULLANICI BİLGİLERİ
//    [HttpGet("Current")]
//    [Authorize]
//    public IActionResult GetCurrentUser()
//    {
//        var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
//        var rolId = User.FindFirst(ClaimTypes.Role)?.Value;

//        return Ok(new
//        {
//            kullaniciId = kullaniciId,
//            rolId = rolId,
//            kullaniciAdi = User.Identity.Name,
//            email = User.FindFirst(ClaimTypes.Email)?.Value,
//            isAuthenticated = User.Identity.IsAuthenticated
//        });
//    }

//    [HttpGet("{id}")]
//    [Authorize]
//    public ActionResult<KullaniciDto> GetKullanici(int id)
//    {
//        var kullanici = _kullaniciEntity.GetById(id);
//        if (kullanici == null)
//            return NotFound(new { mesaj = "Kullanıcı bulunamadı" });
//        return Ok(kullanici);
//    }

//    [HttpPost]
//    [Authorize]
//    public IActionResult Ekle([FromBody] KullaniciDto dto)
//    {
//        var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
//        if (rolId != "1")
//        {
//            return Forbid("Bu işlem için yetkiniz yok");
//        }

//        var mesaj = _kullaniciEntity.Ekle(dto);
//        if (mesaj.StartsWith("Hata"))
//            return BadRequest(new { mesaj });

//        var liste = _kullaniciEntity.Listele();
//        return Ok(new { mesaj, liste });
//    }

//    [HttpPut("{id}")]
//    [Authorize]
//    public IActionResult Guncelle(int id, [FromBody] KullaniciDto dto)
//    {
//        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
//        var rolId = User.FindFirst(ClaimTypes.Role)?.Value;

//        if (currentUserId != id.ToString() && rolId != "1")
//        {
//            return Forbid("Bu işlem için yetkiniz yok");
//        }

//        dto.KullaniciId = id;
//        var mesaj = _kullaniciEntity.Guncelle(dto);
//        if (mesaj.StartsWith("Hata"))
//            return BadRequest(new { mesaj });

//        var liste = _kullaniciEntity.Listele();
//        return Ok(new { mesaj, liste });
//    }

//    [HttpDelete("{id}")]
//    [Authorize]
//    public IActionResult Sil(int id)
//    {
//        var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
//        if (rolId != "1")
//        {
//            return Forbid("Bu işlem için yetkiniz yok");
//        }

//        var mesaj = _kullaniciEntity.Sil(id);
//        if (mesaj.StartsWith("Hata"))
//            return BadRequest(new { mesaj });

//        var liste = _kullaniciEntity.Listele();
//        return Ok(new { mesaj, liste });
//    }

//    [HttpGet]
//    [Authorize]
//    public ActionResult<IEnumerable<KullaniciDto>> Listele()
//    {
//        var liste = _kullaniciEntity.Listele();
//        return Ok(liste);
//    }
//}
////using Command;
////using Microsoft.AspNetCore.Mvc;
////using Microsoft.AspNetCore.Authentication;
////using Microsoft.AspNetCore.Authentication.Cookies;
////using Microsoft.AspNetCore.Authorization;
////using ProjeTakipEntity;
////using System.Security.Claims;

////namespace ProjeTakipAPI.Controllers;

////[ApiController]
////[Route("[controller]")]
////public class KullaniciController : ControllerBase
////{
////    private readonly KullaniciEntity _kullaniciEntity;

////    public KullaniciController()
////    {
////        _kullaniciEntity = new KullaniciEntity();
////    }

////    //[HttpPost("Giris")]
////    //public async Task<ActionResult<KullaniciLoginResultDto>> GirisYap([FromBody] KullaniciGirisDto dto)
////    //{
////    //    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
////    //    var sonuc = _kullaniciEntity.Giris(dto);

////    //    if (!sonuc.BasariliMi)
////    //        return Unauthorized(sonuc);
////    //    var claims = new List<Claim>
////    //    {
////    //         new Claim(ClaimTypes.NameIdentifier, sonuc.KullaniciId.ToString()),
////    //         new Claim("TcNo", dto.TcNo),
////    //         new Claim(ClaimTypes.Role, sonuc.RolId.ToString()) // değiştirildi

////    //    };

////    //    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
////    //    var principal = new ClaimsPrincipal(identity);

////    //    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
////    //    Console.WriteLine("Giriş yapılan kullanıcı:");
////    //    Console.WriteLine($"KullaniciId: {sonuc.KullaniciId}");
////    //    Console.WriteLine($"RolId: {sonuc.RolId}");

////    //    return Ok(sonuc);

////    //}
////    [HttpPost("Giris")]
////    //mevcut kullanıcı bilgileri olmadığı için Authorize yapmadık
////    public IActionResult girisYap([FromBody] KullaniciGirisDto dto)
////    {
////        var sonuc = _kullaniciEntity.Giris(dto);
////        if (!sonuc.BasariliMi)
////            return Unauthorized(sonuc);


////        var dogrulamaKodu = new Random().Next(100000, 999999).ToString();


////        KodHavuzu.Kodlar[dto.TcNo] = dogrulamaKodu;

////        Console.WriteLine($"Kullanıcı {dto.TcNo} için doğrulama kodu: {dogrulamaKodu}");

////        return Ok(new { kodGonderildi = true });
////    }

////    [HttpPost("Dogrula")]
////    public async Task<IActionResult> KoduDogrula([FromBody] KodDogrulamaDto dto)
////    {
////        if (!KodHavuzu.Kodlar.TryGetValue(dto.TcNo, out var kod) || kod != dto.Kod)
////        {
////            return Unauthorized("Kod hatalı veya süresi doldu.");
////        }

////        var sonuc = _kullaniciEntity.Giris(new KullaniciGirisDto { TcNo = dto.TcNo, Sifre = dto.Sifre });
////        if (!sonuc.BasariliMi)
////            return Unauthorized("Giriş bilgileri geçersiz.");

////        // cookie listesi
////        var claims = new List<Claim>
////    {
////        new Claim(ClaimTypes.NameIdentifier, sonuc.KullaniciId.ToString()),
////        new Claim("TcNo", dto.TcNo),
////        new Claim(ClaimTypes.Role, sonuc.RolId.ToString())
////    };

////        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
////        var principal = new ClaimsPrincipal(identity);
////        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);


////        KodHavuzu.Kodlar.Remove(dto.TcNo);

////        return Ok("Doğrulama başarılı");
////    }
////    public static class KodHavuzu
////    {
////        public static Dictionary<string, string> Kodlar = new Dictionary<string, string>();
////    }



////    // ÇIKIŞ
////    [HttpPost("Cikis")]
////    [Authorize]
////    public async Task<IActionResult> CikisYap()
////    {
////        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
////        return Ok(new { mesaj = "Başarıyla çıkış yapıldı" });
////    }
////    //MEVCUT KULLANICI BİLGİLERİ
////    [HttpGet("Current")]
////    [Authorize]
////    public IActionResult GetCurrentUser()
////    {
////        var kullaniciId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
////        var rolId = User.FindFirst(ClaimTypes.Role)?.Value; 

////        return Ok(new
////        {
////            kullaniciId = kullaniciId,
////            rolId = rolId,
////            kullaniciAdi = User.Identity.Name,
////            email = User.FindFirst(ClaimTypes.Email)?.Value,
////            isAuthenticated = User.Identity.IsAuthenticated
////        });
////    }
////    [HttpGet("{id}")]
////    [Authorize] // Giriş yapmış kullanıcı gerekli
////    public ActionResult<KullaniciDto> GetKullanici(int id)
////    {
////        var kullanici = _kullaniciEntity.GetById(id);
////        if (kullanici == null)
////            return NotFound(new { mesaj = "Kullanıcı bulunamadı" });
////        return Ok(kullanici);
////    }


////    [HttpPost]
////    [Authorize] //giriş yapıldıysa kullanılıyor



////    public IActionResult Ekle([FromBody] KullaniciDto dto)
////    {//rol kontrol
////        var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
////        if (rolId != "1") // Admin değilse
////        {
////            return Forbid("Bu işlem için yetkiniz yok");
////        }

////        var mesaj = _kullaniciEntity.Ekle(dto);//spleri çağırdık
////        if (mesaj.StartsWith("Hata"))
////            return BadRequest(new { mesaj });

////        var liste = _kullaniciEntity.Listele();
////        return Ok(new { mesaj, liste });
////    }

////    // GÜNCELLE
////    [HttpPut("{id}")]
////    [Authorize]
////    public IActionResult Guncelle(int id, [FromBody] KullaniciDto dto)
////    {
////        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
////        var rolId = User.FindFirst(ClaimTypes.Role)?.Value;

////        if (currentUserId != id.ToString() && rolId != "1") 
////        {
////            return Forbid("Bu işlem için yetkiniz yok");
////        }

////        dto.KullaniciId = id;
////        var mesaj = _kullaniciEntity.Guncelle(dto);
////        if (mesaj.StartsWith("Hata"))
////            return BadRequest(new { mesaj });

////        var liste = _kullaniciEntity.Listele();
////        return Ok(new { mesaj, liste });
////    }

////    // SİL
////    [HttpDelete("{id}")]
////    [Authorize]
////    public IActionResult Sil(int id)
////    {
////        // Sadece admin silebilir
////        var rolId = User.FindFirst(ClaimTypes.Role)?.Value;
////        if (rolId != "1")
////        {
////            return Forbid("Bu işlem için yetkiniz yok");
////        }

////        var mesaj = _kullaniciEntity.Sil(id);
////        if (mesaj.StartsWith("Hata"))
////            return BadRequest(new { mesaj });

////        var liste = _kullaniciEntity.Listele();
////        return Ok(new { mesaj, liste });
////    }

////    // LİSTELE
////    [HttpGet]
////    [Authorize] 
////    public ActionResult<IEnumerable<KullaniciDto>> Listele()
////    {
////        var liste = _kullaniciEntity.Listele();
////        return Ok(liste);
////    }


////}