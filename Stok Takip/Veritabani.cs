using System;
using System.Data.SqlClient;

namespace Stok_Takip
{
    public static class Veritabani
    {
        public static SqlConnection Baglanti = new SqlConnection("Data Source=SLAYER\\MSSQLSERVER01;Initial Catalog=StokTakip;Integrated Security=True");
    }
}