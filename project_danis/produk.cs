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
using static project_danis.Connection;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace project_danis
{
    public partial class produk : Form
    {
        private string username;
        private SqlCommand cmd;
        private DataSet ds;
        private SqlDataAdapter dataAdapter;
        private Conn conn;


        public produk(string userName)
        {
            InitializeComponent();

            this.Text = "Selamat Datang, " + userName;  // Judul form berubah

            username = userName;
            conn = new Conn();

            LoadData();
        }
        private void LoadData()
        {
            // Pastikan koneksi ditutup secara otomatis menggunakan 'using'
            using (SqlConnection sqlConnection = conn.GetConn())
            {
                try
                {
                    // Tidak perlu memanggil sqlConnection.Open() jika hanya menggunakan SqlDataAdapter.Fill()
                    string query = "SELECT id_produk, id_user, nama_produk, harga, stok, deskripsi, gambar_produk, tanggal_upload FROM produk";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                    {
                        DataSet ds = new DataSet();
                        dataAdapter.Fill(ds, "produk");

                        dataGridView1.DataSource = ds.Tables["produk"];

                        // Pengaturan Header
                        dataGridView1.Columns["id_produk"].HeaderText = "ID_Produk";
                        dataGridView1.Columns["id_user"].HeaderText = "ID_User";
                        dataGridView1.Columns["nama_produk"].HeaderText = "Nama Produk";
                        dataGridView1.Columns["harga"].HeaderText = "Harga";
                        dataGridView1.Columns["stok"].HeaderText = "Stok";
                        dataGridView1.Columns["deskripsi"].HeaderText = "Deskripsi";
                        dataGridView1.Columns["tanggal_upload"].HeaderText = "Tanggal Upload";
                        dataGridView1.Columns["gambar_produk"].Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Load Data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Koneksi ditut
        }

        private void produk_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void txtIdProduk_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNamaProduk.Text) || string.IsNullOrEmpty(txtHarga.Text))
            {
                MessageBox.Show("Silakan masukkan nama produk dan harga.", "Input Kosong", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi Input
            if (!int.TryParse(txtIdProduk.Text, out int idProduk) || !decimal.TryParse(txtHarga.Text, out decimal hargaProduk) || !int.TryParse(txtStok.Text, out int stokProduk))
            {
                MessageBox.Show("ID, Harga, atau Stok tidak valid (harus angka).", "Error Validasi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Folder gambar
                string imagesFolder = Path.Combine(Application.StartupPath, "images");
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                // Gunakan class koneksi yang sudah ada dan 'using'
                using (SqlConnection Conn = conn.GetConn())
                {
                    Conn.Open();

                    string sql = "INSERT INTO produk (id_produk, id_user, nama_produk, harga, stok, deskripsi, gambar_produk, tanggal_upload) " +
                                 "VALUES (@id_produk, @id_user, @nama_produk, @harga, @stok, @deskripsi, @gambar_produk, @tanggal_upload)";

                    using (SqlCommand cmd = new SqlCommand(sql, Conn))
                    {
                        cmd.Parameters.AddWithValue("@id_produk", idProduk);
                        cmd.Parameters.AddWithValue("@id_user", UserSession.UserID);
                        cmd.Parameters.AddWithValue("@nama_produk", txtNamaProduk.Text);
                        cmd.Parameters.AddWithValue("@harga", hargaProduk);
                        cmd.Parameters.AddWithValue("@stok", stokProduk);
                        cmd.Parameters.AddWithValue("@deskripsi", txtDes.Text);
                        cmd.Parameters.AddWithValue("@tanggal_upload", DateTime.Now);

                        string fileNameToSave = null;

                        if (guna2CirclePictureBox1.Image != null)
                        {
                            // 🚨 PERBAIKAN: Hanya simpan NAMA FILE ke database
                            fileNameToSave = txtIdProduk.Text + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".jpg";
                            string imagePath = Path.Combine(imagesFolder, fileNameToSave);

                            // Simpan gambar menggunakan path lengkap
                            // Pastikan menggunakan Bitmap atau MemoryStream jika gambar sedang digunakan (lock file)
                            using (Bitmap bmp = new Bitmap(guna2CirclePictureBox1.Image))
                            {
                                bmp.Save(imagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                            }
                        }

                        // Kirim NAMA FILE ke parameter DB
                        cmd.Parameters.AddWithValue("@gambar_produk", fileNameToSave == null ? (object)DBNull.Value : fileNameToSave);

                        int rows = cmd.ExecuteNonQuery();

                        // ... (bagian sukses/gagal dan Clear Form)
                        if (rows > 0)
                        {
                            MessageBox.Show("Produk berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Clear fields
                            // ...
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Gagal menambahkan produk.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error Tambah Produk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|.jpg;.jpeg;.png;.bmp";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Hapus gambar lama agar tidak terjadi lock file
                if (guna2CirclePictureBox1.Image != null)
                {
                    guna2CirclePictureBox1.Image.Dispose();
                }
                guna2CirclePictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                // Tambahkan Tag untuk menandai bahwa gambar telah diubah
                guna2CirclePictureBox1.Tag = "NewImage";
            }
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtIdProduk.Text = row.Cells["id_produk"].Value.ToString();
                txtNamaProduk.Text = row.Cells["nama_produk"].Value.ToString();
                txtHarga.Text = row.Cells["harga"].Value.ToString();
                txtStok.Text = row.Cells["stok"].Value.ToString();
                txtDes.Text = row.Cells["deskripsi"].Value.ToString();

                // Tampilkan tanggal di DateTimePicker
                if (row.Cells["tanggal_upload"].Value != DBNull.Value)
                {
                    dtpTanggalProduk.Value = Convert.ToDateTime(row.Cells["tanggal_upload"].Value);
                }
                else
                {
                    dtpTanggalProduk.Value = DateTime.Now;
                }


                if (row.Cells["gambar_produk"].Value != DBNull.Value)
                {
                    string imageName = row.Cells["gambar_produk"].Value.ToString();
                    string imagePath = Path.Combine(Application.StartupPath, "images", imageName);

                    if (File.Exists(imagePath))
                    {
                        guna2CirclePictureBox1.Image = Image.FromFile(imagePath);
                    }
                    else
                    {
                        guna2CirclePictureBox1.Image = null;
                    }
                }
                else
                {
                    guna2CirclePictureBox1.Image = null;
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string id = txtIdProduk.Text.Trim();
            string nama = txtNamaProduk.Text.Trim();
            string harga = txtHarga.Text.Trim();
            string stok = txtStok.Text.Trim();
            string deskripsi = txtDes.Text.Trim();

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Pilih produk yang akan diupdate.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi dan parsing
            if (!decimal.TryParse(harga, out decimal hargaProduk) || !int.TryParse(stok, out int stokProduk))
            {
                MessageBox.Show("Harga atau Stok tidak valid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string folderGambar = Path.Combine(Application.StartupPath, "images");
            if (!Directory.Exists(folderGambar))
            {
                Directory.CreateDirectory(folderGambar);
            }

            string gambarPathDB = null; // Nilai yang akan disimpan ke kolom gambar_produk (hanya nama file)

            using (SqlConnection Conn = conn.GetConn())
            {
                try
                {
                    Conn.Open();

                    // --- Langkah 1: Ambil Nama File Gambar Lama ---
                    string queryGetImage = "SELECT gambar_produk FROM produk WHERE id_produk = @id";
                    string gambarLama;
                    using (SqlCommand cmd = new SqlCommand(queryGetImage, Conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        gambarLama = cmd.ExecuteScalar()?.ToString() ?? string.Empty;
                    }

                    // --- Langkah 2: Proses Gambar Baru (Jika Ada) ---
                    if (guna2CirclePictureBox1.Image != null && guna2CirclePictureBox1.Tag != null && guna2CirclePictureBox1.Tag.ToString() == "NewImage")
                    {
                        // User telah memilih gambar baru (Asumsi: Anda set Tag = "NewImage" di btnUpload_Click)

                        // Buat nama file baru (agar tidak overwrite file lama)
                        string ext = ".jpg"; // Asumsi default, atau ambil ekstensi dari openFileDialog
                        string namaFileBaru = $"{id}_{DateTime.Now:yyyyMMddHHmmss}{ext}";
                        string tempPath = Path.Combine(folderGambar, namaFileBaru);

                        // Simpan gambar baru
                        using (Bitmap bmp = new Bitmap(guna2CirclePictureBox1.Image))
                        {
                            bmp.Save(tempPath, System.Drawing.Imaging.ImageFormat.Jpeg);
                        }

                        // Simpan NAMA FILE BARU ke DB
                        gambarPathDB = namaFileBaru;

                        // Hapus file lama (Opsional, untuk menghemat ruang)
                        if (!string.IsNullOrEmpty(gambarLama))
                        {
                            string fullPathLama = Path.Combine(folderGambar, gambarLama);
                            if (File.Exists(fullPathLama))
                            {
                                File.Delete(fullPathLama);
                            }
                        }
                        guna2CirclePictureBox1.Tag = null; // Reset tag
                    }
                    else
                    {
                        // Jika tidak memilih gambar baru, gunakan nama file gambar lama
                        gambarPathDB = string.IsNullOrEmpty(gambarLama) ? null : gambarLama;
                    }

                    // --- Langkah 3: UPDATE produk ---
                    string updateQuery = @"UPDATE produk 
                                        SET nama_produk=@nama, harga=@harga, stok=@stok, deskripsi=@deskripsi, 
                                            gambar_produk=@gambar_produk, tanggal_upload=@tanggal
                                        WHERE id_produk=@id";

                    using (SqlCommand cmdUpdate = new SqlCommand(updateQuery, Conn))
                    {
                        cmdUpdate.Parameters.AddWithValue("@id", id);
                        cmdUpdate.Parameters.AddWithValue("@nama", nama);
                        cmdUpdate.Parameters.AddWithValue("@harga", hargaProduk);
                        cmdUpdate.Parameters.AddWithValue("@stok", stokProduk);
                        cmdUpdate.Parameters.AddWithValue("@deskripsi", deskripsi);
                        // Mengirim nama file singkat atau DBNull.Value
                        cmdUpdate.Parameters.AddWithValue("@gambar_produk", gambarPathDB == null ? (object)DBNull.Value : gambarPathDB);
                        cmdUpdate.Parameters.AddWithValue("@tanggal", DateTime.Now);

                        cmdUpdate.ExecuteNonQuery();
                    }

                    MessageBox.Show("Data berhasil diubah!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // ... (Clear form)
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error Update Produk", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            txtIdProduk.Text = row.Cells["id_produk"].Value.ToString();
            txtNamaProduk.Text = row.Cells["nama_produk"].Value.ToString();
            txtHarga.Text = row.Cells["harga"].Value.ToString();
            txtStok.Text = row.Cells["stok"].Value.ToString();
            txtDes.Text = row.Cells["deskripsi"].Value.ToString();

            // Tampilkan tanggal di DateTimePicker
            if (row.Cells["tanggal_upload"].Value != DBNull.Value)
            {
                dtpTanggalProduk.Value = Convert.ToDateTime(row.Cells["tanggal_upload"].Value);
            }
            else
            {
                dtpTanggalProduk.Value = DateTime.Now;
            }


            if (row.Cells["gambar_produk"].Value != DBNull.Value)
            {
                string imageName = row.Cells["gambar_produk"].Value.ToString();
                string imagePath = Path.Combine(Application.StartupPath, "images", imageName);

                if (File.Exists(imagePath))
                {
                    guna2CirclePictureBox1.Image = Image.FromFile(imagePath);
                }
                else
                {
                    guna2CirclePictureBox1.Image = null;
                }
            }
            else
            {
                guna2CirclePictureBox1.Image = null;
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtIdProduk.Text))
                {
                    MessageBox.Show("Pilih produk yang ingin dihapus!", "Peringatan",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtIdProduk.Text, out int itemId))
                {
                    MessageBox.Show("ID produk tidak valid!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Konfirmasi hapus
                DialogResult dr = MessageBox.Show(
                    "Apakah Anda yakin ingin menghapus produk ini?",
                    "Konfirmasi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (dr == DialogResult.No)
                    return;

                SqlConnection sqlConnection = conn.GetConn();
                sqlConnection.Open();

                // Ambil path gambar dulu
                string getImgQuery = "SELECT gambar_produk FROM produk WHERE id_produk = @id";
                string imagePath = null;

                using (SqlCommand getImgCmd = new SqlCommand(getImgQuery, sqlConnection))
                {
                    getImgCmd.Parameters.AddWithValue("@id", itemId);
                    object result = getImgCmd.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                        imagePath = result.ToString();
                }

                string deleteQuery = "DELETE FROM produk WHERE id_produk = @id_produk";
                using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, sqlConnection))
                {
                    deleteCmd.Parameters.AddWithValue("@id_produk", itemId);
                    deleteCmd.ExecuteNonQuery();
                }

                sqlConnection.Close();

                if (guna2CirclePictureBox1.Image != null)
                {
                    guna2CirclePictureBox1.Image.Dispose();
                    guna2CirclePictureBox1.Image = null;
                }

                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                {
                    File.Delete(imagePath);
                }

                MessageBox.Show("Produk berhasil dihapus!", "Sukses",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // merefresh datagrid
                LoadData();

                txtNamaProduk.Clear();
                txtIdProduk.Clear();
                txtHarga.Clear();
                txtStok.Clear();
                txtDes.Clear();
                guna2CirclePictureBox1.Image = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //SearchData(textBox1.Text.Trim());
        }

        private void SearchData(string keyword)
        {
            SqlConnection sqlConnection = conn.GetConn();
            try
            {
                sqlConnection.Open();

                // Pastikan query SQL memiliki penulisan nama kolom yang benar
                string query = "SELECT id_produk, id_user, nama_produk, harga, stok, deskripsi, gambar_produk, tanggal_upload " +
                               "FROM produk WHERE nama_produk LIKE @keyword";  // Pastikan penulisan nama kolom benar

                cmd = new SqlCommand(query, sqlConnection);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                ds = new DataSet();
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(ds, "produk");

                dataGridView1.DataSource = ds.Tables["produk"];

                // Menyesuaikan header di DataGridView sesuai dengan nama kolom di database
                dataGridView1.Columns["id_produk"].HeaderText = "ID_Produk";
                dataGridView1.Columns["id_user"].HeaderText = "ID_User";
                dataGridView1.Columns["nama_produk"].HeaderText = "Nama_Produk";
                dataGridView1.Columns["harga"].HeaderText = "Harga";
                dataGridView1.Columns["stok"].HeaderText = "Stok";
                dataGridView1.Columns["deskripsi"].HeaderText = "Deskripsi";
                dataGridView1.Columns["tanggal_upload"].HeaderText = "Tanggal Upload";
                dataGridView1.Columns["gambar_produk"].Visible = false; // Menyembunyikan kolom gambar
            }
            catch (Exception ex)
            {
                MessageBox.Show("error: " + ex.Message);  // Menampilkan pesan error jika terjadi masalah
            }
            finally
            {
                sqlConnection.Close();  // Menutup koneksi setelah selesai
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchData(txtSearch.Text.Trim());
        }
    }
}
