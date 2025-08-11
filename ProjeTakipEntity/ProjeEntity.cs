using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Command;
using System.Data;
using System.Data.SqlClient;
using Command.enums;

namespace ProjeTakipEntity
{
    public class ProjeEntity
    {
        string connectionString = @"Server=LAPTOP-CD8ACEI3\SQLEXPRESS;Database=proje;Trusted_Connection=True;";

        public string Ekle(ProjeDto dto, int girisYapanKullaniciId)
        {
            // Kullanıcının rolünü veritabanından çek
            string rolGetirQuery = "SELECT RolId FROM Kisi WHERE kisiId = @id";
            int rolId;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(rolGetirQuery, con);
                cmd.Parameters.AddWithValue("@id", girisYapanKullaniciId);

                con.Open();
                object result = cmd.ExecuteScalar();
                if (result == null)
                {
                    return "hata: Kullanıcı bulunamadı.";
                }

                rolId = Convert.ToInt32(result);
            }

            // Rol kontrolü - Sadece ProjeYöneticisi (0) ve Teknik (2) ekleme yapabilir
            if ((rol)rolId != rol.ProjeYoneticisi && (rol)rolId != rol.Teknik)
            {
                return "hata: Proje ekleme yetkiniz yok. Sadece Proje Yöneticisi ve Teknik ekleyebilir.";
            }

            // EKLEME işlemi
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spProjeEkle", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IsOnceligi", dto.IsOnceligi);
                cmd.Parameters.AddWithValue("@ProjeYoneticisiId", dto.ProjeYoneticisiId);
                cmd.Parameters.AddWithValue("@PlanlananBaslangic", dto.PlanlananBaslangic);
                cmd.Parameters.AddWithValue("@PlanlananBitis", dto.PlanlananBitis);
                cmd.Parameters.AddWithValue("@GerceklesenBaslangic", dto.GerceklesenBaslangic);
                cmd.Parameters.AddWithValue("@GerceklesenBitis", dto.GerceklesenBitis);
                cmd.Parameters.AddWithValue("@Dokuman", dto.Dokuman);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return "proje eklendi.";
                }
                catch (Exception ex)
                {
                    return "hata: " + ex.Message;
                }
            }
        }

        public string Guncelle(ProjeDto dto, int girisYapanKullaniciId)
        {
            // Kullanıcının rolünü veritabanından çek
            string rolGetirQuery = "SELECT RolId FROM Kisi WHERE KisiId = @id";
            int rolId;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(rolGetirQuery, con);
                cmd.Parameters.AddWithValue("@id", girisYapanKullaniciId);

                con.Open();
                object result = cmd.ExecuteScalar();
                if (result == null)
                {
                    return "hata: Kullanıcı bulunamadı.";
                }

                rolId = Convert.ToInt32(result);
            }

            // Rol kontrolü - Sadece ProjeYöneticisi (0) ve Teknik (2) güncelleme yapabilir
            if ((rol)rolId != rol.ProjeYoneticisi && (rol)rolId != rol.Teknik)
            {
                return "hata: Proje güncelleme yetkiniz yok. Sadece Proje Yöneticisi ve Teknik güncelleyebilir.";
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spProjeGuncelle", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProjeId", dto.ProjeId);
                cmd.Parameters.AddWithValue("@IsOnceligi", dto.IsOnceligi);
                cmd.Parameters.AddWithValue("@ProjeYoneticisiId", dto.ProjeYoneticisiId);
                cmd.Parameters.AddWithValue("@PlanlananBaslangic", dto.PlanlananBaslangic);
                cmd.Parameters.AddWithValue("@PlanlananBitis", dto.PlanlananBitis);
                cmd.Parameters.AddWithValue("@GerceklesenBaslangic", dto.GerceklesenBaslangic);
                cmd.Parameters.AddWithValue("@GerceklesenBitis", dto.GerceklesenBitis);
                cmd.Parameters.AddWithValue("@Dokuman", dto.Dokuman);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return "proje güncellendi.";
                }
                catch (Exception ex)
                {
                    return "hata:" + ex.Message;
                }
            }
        }

        public string Sil(int id, int girisYapanKullaniciId)
        {
            // Kullanıcının rolünü veritabanından çek
            string rolGetirQuery = "SELECT RolId FROM Kisi WHERE KisiId = @id";
            int rolId;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(rolGetirQuery, con);
                cmd.Parameters.AddWithValue("@id", girisYapanKullaniciId);

                con.Open();
                object result = cmd.ExecuteScalar();
                if (result == null)
                {
                    return "hata: Kullanıcı bulunamadı.";
                }

                rolId = Convert.ToInt32(result);
            }

            // Rol kontrolü - Sadece ProjeYöneticisi (0) ve Teknik (2) silme yapabilir
            if ((rol)rolId != rol.ProjeYoneticisi && (rol)rolId != rol.Teknik)
            {
                return "hata: Proje silme yetkiniz yok. Sadece Proje Yöneticisi ve Teknik silebilir.";
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("spProjeSil", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProjeId", id);
                    cmd.ExecuteNonQuery();
                }
                return "Başarılı";
            }
            catch (Exception ex)
            {
                return "hata: " + ex.Message;
            }
        }

        // Kişiid den projeyi yakalamak için
        public List<ProjeDto> KisiyeGoreListele(int kisiId, int rolId)
        {
            List<ProjeDto> liste = new List<ProjeDto>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spProjeleriKisiyeGoreListele", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@KisiId", kisiId);
                cmd.Parameters.AddWithValue("@RolId", rolId);

                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new ProjeDto
                            {
                                ProjeId = reader.GetInt64(reader.GetOrdinal("projeId")),
                                IsOnceligi = reader.GetString(reader.GetOrdinal("isOnceligi")),
                                ProjeYoneticisiId = reader.GetInt64(reader.GetOrdinal("ProjeYoneticisiId")),
                                PlanlananBaslangic = reader.GetDateTime(reader.GetOrdinal("planlananBaslangic")),
                                PlanlananBitis = reader.GetDateTime(reader.GetOrdinal("planlananBitis")),
                                GerceklesenBaslangic = reader.GetDateTime(reader.GetOrdinal("gerceklesenBaslangic")),
                                GerceklesenBitis = reader.GetDateTime(reader.GetOrdinal("gerceklesenBitis")),
                                Dokuman = reader.GetString(reader.GetOrdinal("dokuman"))
                            };
                            liste.Add(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Hata: " + ex.Message);
                }
            }

            return liste;
        }

        public ProjeDto Oku(long projeId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spProjeOku", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProjeId", projeId);

                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ProjeDto
                            {
                                ProjeId = reader.GetInt64(reader.GetOrdinal("ProjeId")),
                                IsOnceligi = reader.GetString(reader.GetOrdinal("isOnceligi")),
                                ProjeYoneticisiId = reader.GetInt64(reader.GetOrdinal("ProjeYoneticisiId")),
                                PlanlananBaslangic = reader.GetDateTime(reader.GetOrdinal("PlanlananBaslangic")),
                                PlanlananBitis = reader.GetDateTime(reader.GetOrdinal("PlanlananBitis")),
                                GerceklesenBaslangic = reader.GetDateTime(reader.GetOrdinal("GerceklesenBaslangic")),
                                GerceklesenBitis = reader.GetDateTime(reader.GetOrdinal("GerceklesenBitis")),
                                Dokuman = reader.GetString(reader.GetOrdinal("Dokuman")),
                            };
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Hata: " + ex.Message);
                    return null;
                }
            }
        }

        public List<ProjeDto> Listele()
        {
            List<ProjeDto> liste = new List<ProjeDto>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spProjeListele", con);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new ProjeDto();
                            item.ProjeId = reader.GetInt64(reader.GetOrdinal("ProjeId"));
                            item.IsOnceligi = reader.GetString(reader.GetOrdinal("isOnceligi"));
                            item.ProjeYoneticisiId = reader.GetInt64(reader.GetOrdinal("projeYoneticisiId"));
                            item.PlanlananBaslangic = reader.GetDateTime(reader.GetOrdinal("PlanlananBaslangic"));
                            item.PlanlananBitis = reader.GetDateTime(reader.GetOrdinal("PlanlananBitis"));
                            item.GerceklesenBaslangic = reader.GetDateTime(reader.GetOrdinal("GerceklesenBaslangic"));
                            item.GerceklesenBitis = reader.GetDateTime(reader.GetOrdinal("GerceklesenBitis"));
                            item.Dokuman = reader.GetString(reader.GetOrdinal("Dokuman"));
                            liste.Add(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Hata: " + ex.Message);
                }
            }

            return liste;
        }
    }
}
