using Microsoft.AspNetCore.Mvc;
using System;
using ProjeTakipEntity;
using Command;

using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;

namespace ProjeTakipAPI.Controllers;
[ApiController]
[Route("[controller]")]
public class KisiController : ControllerBase
{
    private readonly ILogger<KisiController> _logger;
    private readonly KisiEntity _kisiEntity;

    public KisiController(ILogger<KisiController> logger)
    {
        _logger = logger;
        _kisiEntity = new KisiEntity();
    }
    //EKLE
    [HttpPost]
    public ActionResult<object> Ekle([FromBody] KisiDto dto)
    {
        var mesaj = _kisiEntity.Ekle(dto);

        if (mesaj.StartsWith("hata"))
            return BadRequest(mesaj);

        var liste = _kisiEntity.Listele();
        return Ok(new { mesaj, liste });
    }


    //LİSTELE
    [HttpGet]
    public ActionResult<IEnumerable<KisiDto>> Get()
    {
        var liste = _kisiEntity.Listele();
        return Ok(liste);
    }

    //OKU

    [HttpGet("{id}")]
    public ActionResult<KisiDto> Get(int id)
    {
        var kisi = _kisiEntity.Oku(id);
        if (kisi == null)
            return NotFound("İŞ BULUNAMADI");
       return Ok(kisi);
    }


    //GÜNCELLE
    [HttpPut]
    public ActionResult<object> Guncelle([FromBody] KisiDto dto)
    {
        var mesaj = _kisiEntity.Guncelle(dto);

        if (mesaj.StartsWith("hata"))
            return BadRequest(mesaj);

        var liste = _kisiEntity.Listele();
        return Ok(new { mesaj, liste });
    }

  

}
