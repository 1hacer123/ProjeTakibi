using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Command;
using Command.enums;

namespace ProjeTakipEntity
{
    public class KullaniciEntity
    {
        string connectionString = @"Server=LAPTOP-CD8ACEI3\SQLEXPRESS;Database=proje;Trusted_Connection=True;";
      private string Sifrele(string sifre)//yardımcı metot
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(sifre);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
        
        public string Ekle(KullaniciDto dto)
        {
            using var con = new SqlConnection(connectionString);
            using var cmd = new SqlCommand("spKullaniciEkle", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TcNo", dto.TcNo);
            cmd.Parameters.AddWithValue("@Sifre", Sifrele(dto.Sifre));//şifrelemek için eklendi sha256

           // cmd.Parameters.AddWithValue("@Sifre", dto.AdSoyad);
            cmd.Parameters.AddWithValue("@AdSoyad", dto.AdSoyad);
            cmd.Parameters.AddWithValue("@RolId",dto.RolId);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                return "Kullanıcı başarıyla eklendi.";
            }
            catch (Exception ex)
            {
                return "Hata: " + ex.Message;
            }
        }
        public KullaniciDto GetById(int kullaniciId)
        {
            using var con = new SqlConnection(connectionString);
            string sql = @"
        SELECT KullaniciId, TcNo, AdSoyad, RolId
        FROM Kullanici
        WHERE KullaniciId = @KullaniciId";//kontrol entity içinde yapıldı

            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@KullaniciId", kullaniciId);

            try
            {
                con.Open();
                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new KullaniciDto
                    {
                        KullaniciId = reader.GetInt32("KullaniciId"),
                        TcNo = reader.GetString("TcNo"),
                        AdSoyad = reader.GetString("AdSoyad"),
                        Sifre = "",
                        RolId = (rol)reader.GetInt32("RolId")
                        // RolAdi zaten getter'dan gelir
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata: " + ex.Message);
                return null;
            }
        }

        public string Guncelle(KullaniciDto dto)
        {
            using var con = new SqlConnection(connectionString);
            using var cmd = new SqlCommand("spKullaniciGuncelle", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@KullaniciId", dto.KullaniciId);
            cmd.Parameters.AddWithValue("@TcNo", dto.TcNo);
            cmd.Parameters.AddWithValue("@Sifre", Sifrele(dto.Sifre));//şifreyi hashledik
            cmd.Parameters.AddWithValue("@AdSoyad", dto.AdSoyad);
            cmd.Parameters.AddWithValue("@RolId", dto.RolId);



            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                return "Kullanıcı başarıyla güncellendi.";
            }
            catch (Exception ex)
            {
                return "Hata: " + ex.Message;
            }
        }

        public string Sil(int id)
        {
            using var con = new SqlConnection(connectionString);
            using var cmd = new SqlCommand("spKullaniciSil", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@KullaniciId", id);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                return "Kullanıcı silindi.";
            }
            catch (Exception ex)
            {
                return "Hata: " + ex.Message;
            }
        }

        public List<KullaniciDto> Listele()
        {
            List<KullaniciDto> liste = new();

            using var con = new SqlConnection(connectionString);
            using var cmd = new SqlCommand("spKullaniciListele", con);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                con.Open();
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var item =new KullaniciDto();


                    item.KullaniciId = reader.GetInt32("KullaniciId");
                    item.TcNo = reader.GetString(reader.GetOrdinal("TcNo"));
                    item.AdSoyad = reader.GetString(reader.GetOrdinal("AdSoyad"));
                    item.Sifre = "";
                    item.RolId = (rol)reader.GetInt32(reader.GetOrdinal("RolId"));
                    liste.Add(item);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata: " + ex.Message);
            }

            return liste;
        }

        public KullaniciLoginResultDto Giris(KullaniciGirisDto dto)
        {
            using var con = new SqlConnection(connectionString);
            using var cmd = new SqlCommand("spKullaniciDogrulama", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TcNo", dto.TcNo);
            cmd.Parameters.AddWithValue("@Sifre", Sifrele(dto.Sifre));

            try
            {
                con.Open();
                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new KullaniciLoginResultDto
                    {
                        BasariliMi = true,
                        Mesaj = "Giriş başarılı",
                        AdSoyad = reader["AdSoyad"].ToString(),
                        KullaniciId = Convert.ToInt32(reader["KullaniciId"]),
                        RolId = Convert.ToInt32(reader["RolId"]) 
                    };
                }
                else
                {
                    return new KullaniciLoginResultDto
                    {
                        BasariliMi = false,
                        Mesaj = "TC No veya şifre yanlış"
                    };
                }
            }
            catch (Exception ex)
            {
                return new KullaniciLoginResultDto
                {
                    BasariliMi = false,
                    Mesaj = "Hata: " + ex.Message
                };
            }
        }
        //public void EskiSifreleriHashle()
        //{
        //    using var con = new SqlConnection(connectionString);
        //    using var cmdSelect = new SqlCommand("SELECT KullaniciId, Sifre FROM Kullanici", con);
        //    con.Open();

        //    using var reader = cmdSelect.ExecuteReader();
        //    var kullaniciListesi = new List<(int id, string sifre)>();

        //    while (reader.Read())
        //    {
        //        int id = reader.GetInt32(0);
        //        string eskiSifre = reader.GetString(1);

               
        //        if (eskiSifre.Length > 30 && eskiSifre.Contains("="))
        //            continue;

        //        kullaniciListesi.Add((id, eskiSifre));
        //    }
        //    reader.Close();

        //    foreach (var item in kullaniciListesi)
        //    {
        //        string hashli = Sifrele(item.sifre);
        //        using var cmdUpdate = new SqlCommand("UPDATE Kullanici SET Sifre = @Sifre WHERE KullaniciId = @Id", con);
        //        cmdUpdate.Parameters.AddWithValue("@Sifre", hashli);
        //        cmdUpdate.Parameters.AddWithValue("@Id", item.id);
        //        cmdUpdate.ExecuteNonQuery();
        //    }

        //    Console.WriteLine("Tüm eski şifreler hashlenerek güncellendi.");
        //}


    }
}
