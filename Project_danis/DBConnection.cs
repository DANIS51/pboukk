using Microsoft.Data.SqlClient;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Project_danis
{
    internal class DbConnection
    {
        private const string ConnectionString =
            @"Data Source=MYPCPRO\SQLEXPRESS;Initial Catalog=db_danis;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(ConnectionString);

            try
            {
                conn.Open();
                return conn;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi gagal: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return conn;
            }
        }
    }
}
