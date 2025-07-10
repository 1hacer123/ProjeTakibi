using Command;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using Command.enums;

namespace ProjeTakipEntity
{
    
        public class KisiEntity
        {
            string connectionString = @"Server=LAPTOP-CD8ACEI3\SQLEXPRESS;Database=proje;Trusted_Connection=True;";

            public string Ekle(KisiDto dto)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("spKisiEkle", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@TcKimlikNo", dto.TcKimlikNo);
                    cmd.Parameters.AddWithValue("@Unvan", dto.Unvan);
                    cmd.Parameters.AddWithValue("@Isim", dto.Isim);
                    cmd.Parameters.AddWithValue("@RolId", dto.Rol);

                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery();
                        return "kisi ekle.";
                    }
                    catch (Exception ex)
                    {
                        return "hata: " + ex.Message;
                    }
                }
            }

            public string Guncelle(KisiDto dto)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("spKisiGuncelle", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@KisiId", dto.KisiId);
                    cmd.Parameters.AddWithValue("@TcKimlikNo", dto.TcKimlikNo);
                    cmd.Parameters.AddWithValue("@Unvan", dto.Unvan);
                    cmd.Parameters.AddWithValue("@Isim", dto.Isim);
                    cmd.Parameters.AddWithValue("@RolId", dto.Rol);

                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery();
                        return "Kisi guncellendi";
                    }
                    catch (Exception ex)
                    {
                        return "hata: " + ex.Message;
                    }
                }
            }

            public KisiDto Oku(int kisiId)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("spKisiOku", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@KisiId", kisiId);

                    try
                    {
                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                            return new KisiDto
                            {
                                KisiId = reader.GetFieldValue<long>("kisiId"),
                                TcKimlikNo = reader.GetString(reader.GetOrdinal("tcKimlikNo")),
                                Unvan = reader.GetString(reader.GetOrdinal("unvan")),
                                Isim = reader.GetString(reader.GetOrdinal("isim")),
                                Rol = (rol)reader.GetInt32(reader.GetOrdinal("rolId"))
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
                        Console.WriteLine("hata:" + ex.Message);
                        return null;
                    }
                }
            }
    
        public List<KisiDto> Listele()
            {
                List<KisiDto> liste = new List<KisiDto>();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("spKisiListele", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                            var item = new KisiDto();
                            item.KisiId = reader.GetFieldValue<long>("kisiId");
                            
                            item.TcKimlikNo = reader.GetString(reader.GetOrdinal("tcKimlikNo"));
                            item.Unvan = reader.GetString(reader.GetOrdinal("unvan"));
                            item.Isim = reader.GetString(reader.GetOrdinal("isim"));
                            item.Rol = (rol)reader.GetInt32(reader.GetOrdinal("rolId"));
                                liste.Add(item);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("hata:" + ex.Message);
                    }
                }

                return liste;
            }
        }
    }

