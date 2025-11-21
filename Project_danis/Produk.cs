using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_danis
{
    public partial class Produk : Form
    {
        public Produk()
        {
            InitializeComponent();
        }

        // ==============================
        // Load data ke DataGridView
        // ==============================
        private void LoadData()
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string query = "SELECT id_produk, nama_produk, stok, harga, deskripsi FROM produk";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                datagrid.DataSource = dt;
            }
        }

        // ==============================
        // Convert PictureBox Image ke byte[]
        // ==============================
        private byte[] ImageToByte(PictureBox pb)
        {
            if (pb.Image == null) return null;
            using (MemoryStream ms = new MemoryStream())
            {
                pb.Image.Save(ms, pb.Image.RawFormat);
                return ms.ToArray();
            }
        }

        // ==============================
        // Load gambar dari database berdasarkan ID
        // ==============================
        private void LoadImage(int id)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT gambar FROM produk WHERE id_produk=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);

                byte[] img = cmd.ExecuteScalar() as byte[];
                if (img != null)
                {
                    using (MemoryStream ms = new MemoryStream(img))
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

        // ==============================
        // Form Load
        // ==============================
        private void Produk_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // ==============================
        // Tombol Tambah
        // ==============================
        private void tambah_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string query = "INSERT INTO produk (nama_produk, stok, harga, deskripsi, gambar) " +
                               "VALUES (@nama, @stok, @harga, @deskripsi, @gambar)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nama", txtp.Text);
                cmd.Parameters.AddWithValue("@stok", int.Parse(txts.Text));
                cmd.Parameters.AddWithValue("@harga", decimal.Parse(txth.Text));
                cmd.Parameters.AddWithValue("@deskripsi", deskripsi.Text);
                cmd.Parameters.AddWithValue("@gambar", ImageToByte(gambarp));
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Produk berhasil ditambahkan!");
            LoadData();
        }

        // ==============================
        // Tombol Pilih Gambar
        // ==============================
        private void gg_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                gambarp.Image = Image.FromFile(ofd.FileName);
            }
        }

        // ==============================
        // Klik DataGridView
        // ==============================
        private void datagrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = datagrid.Rows[e.RowIndex];
                txtp.Text = row.Cells["nama_produk"].Value.ToString();
                txts.Text = row.Cells["stok"].Value.ToString();
                txth.Text = row.Cells["harga"].Value.ToString();
                deskripsi.Text = row.Cells["deskripsi"].Value.ToString();
                int id = Convert.ToInt32(row.Cells["id_produk"].Value);
                LoadImage(id);
            }
        }

        // ==============================
        // Tombol Edit
        // ==============================
        private void edit_Click(object sender, EventArgs e)
        {
            if (datagrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data yang ingin diedit!");
                return;
            }

            int id = Convert.ToInt32(datagrid.SelectedRows[0].Cells["id_produk"].Value);
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string query = @"UPDATE produk SET 
                                 nama_produk=@nama, 
                                 stok=@stok,
                                 harga=@harga,
                                 deskripsi=@deskripsi,
                                 gambar=@gambar
                                 WHERE id_produk=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nama", txtp.Text);
                cmd.Parameters.AddWithValue("@stok", int.Parse(txts.Text));
                cmd.Parameters.AddWithValue("@harga", decimal.Parse(txth.Text));
                cmd.Parameters.AddWithValue("@deskripsi", deskripsi.Text);
                cmd.Parameters.AddWithValue("@gambar", ImageToByte(gambarp));
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Produk berhasil diupdate!");
            LoadData();
        }

        // ==============================
        // Tombol Hapus
        // ==============================
        private void hapus_Click(object sender, EventArgs e)
        {
            if (datagrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data yang ingin dihapus!");
                return;
            }

            int id = Convert.ToInt32(datagrid.SelectedRows[0].Cells["id_produk"].Value);
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM produk WHERE id_produk=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Produk berhasil dihapus!");
            LoadData();
        }
    }
}
