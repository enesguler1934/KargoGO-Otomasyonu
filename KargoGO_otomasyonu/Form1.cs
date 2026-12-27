using System.Data.SQLite;
namespace KargoGO_otomasyonu
{
    public partial class Formgiris : Form
    {
        public Formgiris()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            FrmKayitOl kayit = new FrmKayitOl();
            kayit.ShowDialog();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
        string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.");
                return;
            }

            int personelID;
            string adSoyad;

            try
            {
                using (SQLiteConnection connection =
                       Veritabani.BaglantiOlustur())
                {
                    connection.Open();

                    using (SQLiteCommand cmd = new SQLiteCommand())
                    {
                        cmd.Connection = connection;

                        cmd.CommandText = @"SELECT * FROM Personeller
                    WHERE KullaniciAdi = @kullaniciAdi";

                        cmd.Parameters.AddWithValue("@kullaniciAdi",
                            txtKullaniciAdi.Text.Trim());

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
                                return;
                            }

                            string kayitliHash =
                                reader["SifreHash"].ToString();

                            if (!Veritabani.SifreDogrula(
                                txtSifre.Text, kayitliHash))
                            {
                                MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
                                return;
                            }

                            personelID = Convert.ToInt32(reader["PersonelID"]);

                            adSoyad = reader["Ad"].ToString() + " " +
                                      reader["Soyad"].ToString();
                        }
                    }

                    connection.Close();
                }

                MessageBox.Show("Giriş başarılı.");

                FrmAnaMenu anaMenu = new FrmAnaMenu();

                anaMenu.PersonelID = personelID;
                anaMenu.PersonelAdSoyad = adSoyad;

                txtSifre.Clear();

                this.Hide();
                anaMenu.ShowDialog();

                if (!this.IsDisposed)
                    this.Show();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
