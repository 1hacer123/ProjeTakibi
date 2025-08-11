using Command;
using System.Data;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Data.SqlClient;
using Command.enums;



namespace ProjeTakipEntity
{
    public class IsEntity
    {
        public string Ekle(IsDto dto)
        {
            string connectionString = @"Server=LAPTOP-CD8ACEI3\SQLEXPRESS;Database=proje;Trusted_Connection=True;"; 

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spIsEkle", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Ad", dto.Ad);
                cmd.Parameters.AddWithValue("@TurId", dto.TurId); 
                cmd.Parameters.AddWithValue("@AnalizDokumani", dto.AnalizDokumani);
                cmd.Parameters.AddWithValue("@PlanlananBaslangic", dto.PlanlananBaslangic);
                cmd.Parameters.AddWithValue("@PlanlananBitis", dto.PlanlananBitis);
                cmd.Parameters.AddWithValue("@GerceklesenBaslangic", dto.GerceklesenBaslangic);
                cmd.Parameters.AddWithValue("@GerceklesenBitis", dto.GerceklesenBitis);
                cmd.Parameters.AddWithValue("@Sure", dto.Sure);
                cmd.Parameters.AddWithValue("@CalismaId", dto.CalismaId);//eklendi
                cmd.Parameters.AddWithValue("KisiId", dto.KisiId);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return "İş eklendi.";
                }
                catch (Exception ex)
                {
                    return "Hata: " + ex.Message;
                }
            }
        }
        public string Guncelle(IsDto dto)
        {
            string connectionString = @"Server=LAPTOP-CD8ACEI3\SQLEXPRESS;Database=proje;Trusted_Connection=True;"; 
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spIsGuncelle", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Parameters.AddWithValue("@IsId", dto.IsId); 
                cmd.Parameters.AddWithValue("@Ad", dto.Ad);
                cmd.Parameters.AddWithValue("@TurId", dto.TurId);
                cmd.Parameters.AddWithValue("@AnalizDokumani", dto.AnalizDokumani);
                cmd.Parameters.AddWithValue("@PlanlananBaslangic", dto.PlanlananBaslangic);
                cmd.Parameters.AddWithValue("@PlanlananBitis", dto.PlanlananBitis);
                cmd.Parameters.AddWithValue("@GerceklesenBaslangic", dto.GerceklesenBaslangic);
                cmd.Parameters.AddWithValue("@GerceklesenBitis", dto.GerceklesenBitis);
                cmd.Parameters.AddWithValue("@Sure", dto.Sure);
                cmd.Parameters.AddWithValue("@CalismaId", dto.CalismaId);//eklendi
                cmd.Parameters.AddWithValue("KisiId", dto.KisiId);


                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return "is güncellendi.";
                }
                catch (Exception ex)
                {
                    return "hata:" + ex.Message;
                }
            }
        }
        public IsDto Oku(int isId)
        {
            string connectionString = @"Server=LAPTOP-CD8ACEI3\SQLEXPRESS;Database=proje;Trusted_Connection=True;"; 
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spIsOku", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IsId", isId);

                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new IsDto
                            {
                                IsId = reader.GetFieldValue<long>("isId"),
                                Ad = reader.GetString(reader.GetOrdinal("Ad")),
                                TurId = (isTuru)reader.GetInt32(reader.GetOrdinal("TurId")),
                                AnalizDokumani = reader.GetString(reader.GetOrdinal("AnalizDokumani")),
                                PlanlananBaslangic = reader.GetDateTime(reader.GetOrdinal("PlanlananBaslangic")),
                                PlanlananBitis = reader.GetDateTime(reader.GetOrdinal("PlanlananBitis")),
                                GerceklesenBaslangic = reader.GetDateTime(reader.GetOrdinal("GerceklesenBaslangic")),
                                GerceklesenBitis = reader.GetDateTime(reader.GetOrdinal("GerceklesenBitis")),
                                Sure = reader.GetInt32(reader.GetOrdinal("Sure")),
                                CalismaId = reader.GetFieldValue<long>("CalismaId"),//eklendi
                                KisiId = reader.GetFieldValue<long>("KisiId")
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


        public List<IsDto> Listele()
        {
            Console.WriteLine("IsEntity.Listele() içine girildi");

            string connectionString = @"Server=LAPTOP-CD8ACEI3\SQLEXPRESS;Database=proje;Trusted_Connection=True;"; 
            List <IsDto> liste = new();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spIsListele", con);
                cmd.CommandType = CommandType.StoredProcedure;


                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new IsDto();


                            item.IsId = reader.GetFieldValue<long>("isId");
                            item.Ad = reader.GetString(reader.GetOrdinal("Ad"));
                            item.TurId = (isTuru)reader.GetInt32(reader.GetOrdinal("TurId"));
                            item.AnalizDokumani = reader.GetString(reader.GetOrdinal("AnalizDokumani"));
                            item.PlanlananBaslangic = reader.IsDBNull(reader.GetOrdinal("PlanlananBaslangic"))
                               ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("PlanlananBaslangic"));

                            item.PlanlananBitis = reader.IsDBNull(reader.GetOrdinal("PlanlananBitis"))
                                ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("PlanlananBitis"));

                            item.GerceklesenBaslangic = reader.IsDBNull(reader.GetOrdinal("GerceklesenBaslangic"))
                                ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("GerceklesenBaslangic"));

                            item.GerceklesenBitis = reader.IsDBNull(reader.GetOrdinal("GerceklesenBitis"))
                                ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("GerceklesenBitis"));
                            item.Sure = reader.GetInt32(reader.GetOrdinal("Sure"));
                            item.CalismaId = reader.GetFieldValue<long>("CalismaId");//eklendi
                            item.KisiId = reader.GetFieldValue<long>("KisiId");
                            liste.Add(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Hata: " + ex.Message);
                    throw;
                }
            }

            return liste;
        }
        public string Sil(int id)
        {
            try
            {
                string connectionString = @"Server=LAPTOP-CD8ACEI3\SQLEXPRESS;Database=proje;Trusted_Connection=True;";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("spIsSil", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IsId", id);
                    cmd.ExecuteNonQuery();
                }
                return "Başarılı";
            }
            catch (Exception ex)
            {
                return "hata: " + ex.Message;
            }
        }




    }



}