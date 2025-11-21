using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_danis
{
    public partial class Form2 : Form
    {
        private int selectedId = -1; 
        public Form2()
        {
            InitializeComponent();
        }

        private void tambah_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNama.Text) || string.IsNullOrEmpty(txtHarga.Text))
            {
                MessageBox.Show("Silakan masukkan nama produk dan harga.", "Input Kosong",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection Conn = DbConnection.GetConnection())
                {
                    Conn.Open();

                    string sql = @"INSERT INTO produk 
                       (nama_produk, stok, harga, deskripsi, gambar_produk, tanggal_upload) 
                       VALUES 
                       (@nama_produk, @stok, @harga, @deskripsi, @gambar_produk, @tanggal_upload)";

                    using (SqlCommand cmd = new SqlCommand(sql, Conn))
                    {
                        // data dari textbox kamu
                        cmd.Parameters.AddWithValue("@nama_produk", txtNama.Text);
                        cmd.Parameters.AddWithValue("@stok", int.Parse(txtStok.Text));
                        cmd.Parameters.AddWithValue("@harga", decimal.Parse(txtHarga.Text));
                        cmd.Parameters.AddWithValue("@deskripsi", txtDeskripsi.Text);

                        // tanggal ambil dari DateTimePicker
                        cmd.Parameters.AddWithValue("@tanggal_upload", guna2DateTimePicker1.Value);

                        // === SIMPAN GAMBAR KE FOLDER ===
                        string imagesFolder = Path.Combine(Application.StartupPath, "images");
                        if (!Directory.Exists(imagesFolder))
                        {
                            Directory.CreateDirectory(imagesFolder);
                        }

                        if (gambarp.Image != null)
                        {
                            // nama file berdasarkan nama produk
                            string imagePath = Path.Combine(imagesFolder, txtNama.Text + ".jpg");

                            gambarp.Image.Save(imagePath, System.Drawing.Imaging.ImageFormat.Jpeg);

                            cmd.Parameters.AddWithValue("@gambar_produk", imagePath);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@gambar_produk", DBNull.Value);
                        }

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Produk berhasil ditambahkan!", "Sukses",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // reset input
                            txtNama.Clear();
                            txtHarga.Clear();
                            txtStok.Clear();
                            txtDeskripsi.Clear();
                            gambarp.Image = null;

 
                        }
                        else
                        {
                            MessageBox.Show("Gagal menambahkan produk.", "Gagal",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnTambahGambar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                gambarp.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Pilih produk dulu!");
                return;
            }

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();

                string query = @"UPDATE produk SET 
              nama_produk=@nama_produk, 
              stok=@stok, 
              harga=@harga, 
              deskripsi=@deskripsi,
              gambar_produk=@gambar_produk
              WHERE id_produk=@id_produk";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_produk", selectedId);
                    cmd.Parameters.AddWithValue("@nama_produk", txtNama.Text);
                    cmd.Parameters.AddWithValue("@stok", int.Parse(txtStok.Text));
                    cmd.Parameters.AddWithValue("@harga", decimal.Parse(txtHarga.Text));
                    cmd.Parameters.AddWithValue("@deskripsi", txtDeskripsi.Text);

                    // Simpan gambar ke folder
                    string imagesFolder = Path.Combine(Application.StartupPath, "images");
                    if (!Directory.Exists(imagesFolder))
                        Directory.CreateDirectory(imagesFolder);

                    string imagePath = Path.Combine(imagesFolder, txtNama.Text + ".jpg");
                    gambarp.Image.Save(imagePath, System.Drawing.Imaging.ImageFormat.Jpeg);

                    cmd.Parameters.AddWithValue("@gambar_produk", imagePath);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Produk berhasil diupdate!");
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Pilih produk dulu!");
                return;
            }

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM produk WHERE id=@id", conn);
                cmd.Parameters.AddWithValue("@id", selectedId);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Produk berhasil dihapus!");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    if (conn == null) return;

                    SqlCommand cmd = new SqlCommand("SELECT * FROM produk WHERE Id=@Id", conn);
                    cmd.Parameters.AddWithValue("@Id", selectedId);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtNama.Text = reader["Nama"].ToString();
                        txtStok.Text = reader["Stok"].ToString();
                        txtHarga.Text = reader["Harga"].ToString();
                        txtDeskripsi.Text = reader["Deskripsi"].ToString();

                        if (reader["Gambar"] != DBNull.Value)
                        {
                            byte[] imgData = (byte[])reader["Gambar"];
                            using (MemoryStream ms = new MemoryStream(imgData))
                            {
                                gambarp.Image = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            gambarp.Image = null;
                        }
                    }
                }
            }
        }
    }
    
}
