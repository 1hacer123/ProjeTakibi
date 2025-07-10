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

        public string Ekle(KullaniciDto dto)
        {
            using var con = new SqlConnection(connectionString);
            using var cmd = new SqlCommand("spKullaniciEkle", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TcNo", dto.TcNo);
            cmd.Parameters.AddWithValue("@Sifre", dto.Sifre);
            cmd.Parameters.AddWithValue("@AdSoyad", dto.AdSoyad);
            cmd.Parameters.AddWithValue("RolId",dto.RolId);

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

        public string Guncelle(KullaniciDto dto)
        {
            using var con = new SqlConnection(connectionString);
            using var cmd = new SqlCommand("spKullaniciGuncelle", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@KullaniciId", dto.KullaniciId);
            cmd.Parameters.AddWithValue("@TcNo", dto.TcNo);
            cmd.Parameters.AddWithValue("@Sifre", dto.Sifre);
            cmd.Parameters.AddWithValue("@AdSoyad", dto.AdSoyad);
            cmd.Parameters.AddWithValue("RolId", dto.RolId);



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

                    
                    item.KullaniciId = (reader.GetOrdinal("KullaniciId"));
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
            cmd.Parameters.AddWithValue("@Sifre", dto.Sifre);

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
                        AdSoyad = reader["AdSoyad"].ToString()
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
    }
}
