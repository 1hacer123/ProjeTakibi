using Command;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace ProjeTakipEntity
{
    public class CalismaEntity
    {
      string connectionString = @"Server=LAPTOP-CD8ACEI3\SQLEXPRESS;Database=proje;Trusted_Connection=True;";

        public string Ekle(CalismaDto dto)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spCalismaEkle", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CalismaId", dto.CalismaId);
                cmd.Parameters.AddWithValue("@CalismaAd", dto.CalismaAd);
                cmd.Parameters.AddWithValue("@ProjeId", dto.ProjeId);
                cmd.Parameters.AddWithValue("@Dokuman", dto.Dokuman);
                cmd.Parameters.AddWithValue("@PlanlananBaslangic", dto.PlanlananBaslangic);
                cmd.Parameters.AddWithValue("@PlanlananBitis", dto.PlanlananBitis);
                cmd.Parameters.AddWithValue("@GerceklesenBaslangic", dto.GerceklesenBaslangic);
                cmd.Parameters.AddWithValue("@GerceklesenBitis", dto.GerceklesenBitis);

                try
                {
                    con.Open();  
                    cmd.ExecuteNonQuery();
                    return "calisma eklendi";
                }
                catch (Exception ex)
                {
                   
                    return "hata:" + ex.Message;
                }
            }
        }

        public string Guncelle(CalismaDto dto)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spCalismaGuncelle", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CalismaId", dto.CalismaId);
                cmd.Parameters.AddWithValue("@CalismaAd", dto.CalismaAd);
                cmd.Parameters.AddWithValue("@PlanlananBaslangic", dto.PlanlananBaslangic);
                cmd.Parameters.AddWithValue("@PlanlananBitis", dto.PlanlananBitis);
                cmd.Parameters.AddWithValue("@GerceklesenBaslangic", dto.GerceklesenBaslangic);
                cmd.Parameters.AddWithValue("@GerceklesenBitis", dto.GerceklesenBitis);
                cmd.Parameters.AddWithValue("@Dokuman", dto.Dokuman);
           
                cmd.Parameters.AddWithValue("@ProjeId", dto.ProjeId);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return "Çalışma başarıyla güncellendi.";
                }
                catch (Exception ex)
                {
                    return "Hata: " + ex.Message;
                }
            }
        }

        public CalismaDto Oku(int calismaId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spCalismaOku", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CalismaId", calismaId);

                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new CalismaDto
                            {
                                CalismaId = reader.GetFieldValue<long>("CalismaId"),
                                CalismaAd = reader.GetString(reader.GetOrdinal("CalismaAd")),
                                PlanlananBaslangic = reader.GetDateTime(reader.GetOrdinal("PlanlananBaslangic")),
                                PlanlananBitis = reader.GetDateTime(reader.GetOrdinal("PlanlananBitis")),
                                GerceklesenBaslangic = reader.GetDateTime(reader.GetOrdinal("GerceklesenBaslangic")),
                                GerceklesenBitis = reader.GetDateTime(reader.GetOrdinal("GerceklesenBitis")),
                                Dokuman = reader.GetString(reader.GetOrdinal("Dokuman")),
                                ProjeId = reader.GetFieldValue<long>("ProjeId")                         };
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
                    SqlCommand cmd = new SqlCommand("spCalismaSil", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CalismaId", id);
                    cmd.ExecuteNonQuery();
                }
                return "Başarılı";
            }
            catch (Exception ex)
            {
                return "hata: " + ex.Message;
            }
        }


        public List<CalismaDto> Listele()
        {
            List<CalismaDto> liste = new();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("dbo.spCalismaListele", con);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new CalismaDto();
                            item.CalismaId = reader.GetFieldValue<long>(reader.GetOrdinal("CalismaId"));
                            item.CalismaAd = reader.IsDBNull(reader.GetOrdinal("CalismaAd")) ? null : reader.GetString(reader.GetOrdinal("CalismaAd"));
                            item.ProjeId = reader.GetFieldValue<long>(reader.GetOrdinal("ProjeId"));

                            item.PlanlananBaslangic = reader.IsDBNull(reader.GetOrdinal("PlanlananBaslangic"))
                                ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("PlanlananBaslangic"));

                            item.PlanlananBitis = reader.IsDBNull(reader.GetOrdinal("PlanlananBitis"))
                                ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("PlanlananBitis"));

                            item.GerceklesenBaslangic = reader.IsDBNull(reader.GetOrdinal("GerceklesenBaslangic"))
                                ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("GerceklesenBaslangic"));

                            item.GerceklesenBitis = reader.IsDBNull(reader.GetOrdinal("GerceklesenBitis"))
                                ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("GerceklesenBitis"));

                            item.Dokuman = reader.IsDBNull(reader.GetOrdinal("Dokuman")) ? null : reader.GetString(reader.GetOrdinal("Dokuman"));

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
