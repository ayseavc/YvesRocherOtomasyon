using MySql.Data.MySqlClient;
using System.Data;

namespace StokTakipFinal.DAL
{
    public static class Baglanti
    {
        public static string Adres = "Server=172.21.54.253;Database=26_132430038;Uid=26_132430038;Pwd=İnif123.;";
        public static DataTable ExecuteQuery(string query, MySqlParameter[] parameters)
        {
            DataTable tablo = new DataTable();
            using (MySqlConnection baglanti = new MySqlConnection("Server=172.21.54.253;Database=26_132430038;Uid=26_132430038;Pwd=İnif123.;")) 
            {
                using (MySqlCommand komut = new MySqlCommand(query, baglanti))
                {
                    if (parameters != null)
                    {
                        komut.Parameters.AddRange(parameters);
                    }
                    MySqlDataAdapter adaptor = new MySqlDataAdapter(komut);
                    adaptor.Fill(tablo);
                }
            }
            return tablo;
        }
    }
}