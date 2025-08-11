using Command.enums;

namespace Command
{
    public class KisiDto
    {
        public String Isim { get; set; }
        public String Unvan { get; set; }
        public String TcKimlikNo { get; set; }
        public long KisiId { get; set; }
        public rol Rol { get; set; }




    }
    public class CalismaDto
    {
        public long CalismaId { get; set; }
        public string? CalismaAd { get; set; }
        public long ProjeId { get; set; }
        public string? Dokuman { get; set; }
        public DateTime? PlanlananBaslangic { get; set; }
        public DateTime? PlanlananBitis { get; set; }
        public DateTime? GerceklesenBaslangic { get; set; }
        public DateTime? GerceklesenBitis { get; set; }
 

    }
    public class IsDto
    {
        public long IsId { get; set; }
        public String Ad { get; set; }
        public isTuru TurId { get; set; }
        public string? AnalizDokumani { get; set; }
        public DateTime? PlanlananBaslangic { get; set; }
        public DateTime? PlanlananBitis { get; set; }
        public DateTime? GerceklesenBaslangic { get; set; }
        public DateTime? GerceklesenBitis { get; set; }
        public int Sure { get; set; }
        public long CalismaId { get; set; }//eklendii

        public long KisiId { get; set; }

    }
    public class ProjeDto
    {
        public long ProjeId { get; set; }
        public String IsOnceligi { get; set; }
        public long ProjeYoneticisiId { get; set; }//->bunun değişmesi gereki kiisId yerine projeyonetici gelcek ya =değişti
        public DateTime PlanlananBaslangic { get; set; }
        public DateTime PlanlananBitis { get; set; }
        public DateTime? GerceklesenBaslangic { get; set; }//null olabilir yaptık
        public DateTime? GerceklesenBitis { get; set; }
        public String Dokuman { get; set; }
        public int rolId { get; set; }

    }
    //yeni eklendi
    public class KullaniciDto
    {
        public int? KullaniciId { get; set; }
        public string TcNo { get; set; }
        public string Sifre { get; set; }
        public string AdSoyad { get; set; }
        public rol RolId { get; set; }//eklendi
        public string RolAdi
        {
            get => RolId.ToString(); // enumdan isme çevir
            set { }//veritanında joinsiz
        }

    }

    public class KullaniciGirisDto
    {//giriş bilgilerini kontrol eder
        public string TcNo { get; set; }
        public string Sifre { get; set; }
    }

    public class KullaniciLoginResultDto
    {//girişten frontta ne dönsün
        public bool BasariliMi { get; set; }
        public string Mesaj { get; set; }
        public string? AdSoyad { get; set; }
        public int RolId { get; set; }
        public int KullaniciId { get; set; }

    
    }
    public class KullaniciSessionDto
    {
        public int KullaniciId { get; set; }
        public int RolId { get; set; }
        public string AdSoyad { get; set; }
        public bool IsAuthenticated { get; set; }
    }
    //2fa için oluşturuldu
    
    public class KodDogrulamaDto
    {
        public string TcNo { get; set; } = string.Empty;
        public string Kod { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
    }

}
