using System.Data.Common;
using System.Data.SqlClient;
 

namespace Project_danis
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Username dan Password harus diisi!",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT id_user, nama FROM users WHERE username = @username AND password = @password";

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                if (conn == null) return; // koneksi gagal

                try
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                MessageBox.Show(
                                    "Login Berhasil! Selamat datang, " + reader["nama"].ToString(),
                                    "Sukses",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information
                                );

                                // buka form utama
                                Produk frm = new Produk();
                                frm.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Username atau Password salah!",
                                    "Peringatan",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi kesalahan:\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

}
