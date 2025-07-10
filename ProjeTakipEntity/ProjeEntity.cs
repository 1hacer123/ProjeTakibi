using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Command;
using System.Data;
using System.Data.SqlClient;

namespace ProjeTakipEntity
{
    public class ProjeEntity
    {
        string connectionString = @"Server=LAPTOP-CD8ACEI3\SQLEXPRESS;Database=proje;Trusted_Connection=True;";

        public string Ekle(ProjeDto dto)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spProjeEkle", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IsOnceligi",dto.IsOnceligi);
                cmd.Parameters.AddWithValue("@KisiId", dto.KisiId);
                cmd.Parameters.AddWithValue("@PlanlananBaslangic",dto.PlanlananBaslangic);
                cmd.Parameters.AddWithValue("@PlanlananBitis", dto.PlanlananBitis);
                cmd.Parameters.AddWithValue("@GerceklesenBaslangic",dto.GerceklesenBaslangic);
                cmd.Parameters.AddWithValue("@GerceklesenBitis",dto.GerceklesenBitis);
                cmd.Parameters.AddWithValue("@Dokuman",dto.Dokuman);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();

                    return "proje klendi.";
                }
                catch (Exception ex)
                {
                    return"hata: " + ex.Message;
                }
            }
        }

        public string Guncelle(ProjeDto dto)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spProjeGuncelle", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProjeId", dto.ProjeId);
                cmd.Parameters.AddWithValue("@IsOnceligi", dto.IsOnceligi);
                cmd.Parameters.AddWithValue("@KisiId", dto.KisiId);
                cmd.Parameters.AddWithValue("@PlanlananBaslangic", dto.PlanlananBaslangic);
                cmd.Parameters.AddWithValue("@PlanlananBitis", dto.PlanlananBitis);
                cmd.Parameters.AddWithValue("@GerceklesenBaslangic", dto.GerceklesenBaslangic);
                cmd.Parameters.AddWithValue("@GerceklesenBitis",dto.GerceklesenBitis);
                cmd.Parameters.AddWithValue("@Dokuman",dto.Dokuman);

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
                                KisiId = reader.GetInt64(reader.GetOrdinal("KisiId")),

                                PlanlananBaslangic = reader.GetDateTime(reader.GetOrdinal("PlanlananBaslangic")),
                                PlanlananBitis =reader.GetDateTime(reader.GetOrdinal("PlanlananBitis")),
                                GerceklesenBaslangic =reader.GetDateTime(reader.GetOrdinal("GerceklesenBaslangic")),
                                GerceklesenBitis =reader.GetDateTime(reader.GetOrdinal("GerceklesenBitis")),
                                Dokuman=reader.GetString(reader.GetOrdinal("Dokuman")),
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
        public string Sil(int id)
        {
            try
            {
                string connectionString = @"Server=LAPTOP-CD8ACEI3\SQLEXPRESS;Database=proje;Trusted_Connection=True;";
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
                            item.IsOnceligi = reader.GetString(reader.GetOrdinal("İsOnceligi"));
                            item.KisiId = reader.GetInt64(reader.GetOrdinal("KisiId"));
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
