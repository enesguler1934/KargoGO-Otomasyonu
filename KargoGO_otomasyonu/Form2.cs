using System.Data.SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KargoGO_otomasyonu
{
    public partial class FrmKayitOl : Form
    {
        public FrmKayitOl()
        {
            InitializeComponent();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
            txtSifreTekrar.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
     string.IsNullOrWhiteSpace(txtSoyad.Text) ||
     string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
     string.IsNullOrWhiteSpace(txtSifre.Text) ||
     string.IsNullOrWhiteSpace(txtSifreTekrar.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }

            if (txtSifre.Text != txtSifreTekrar.Text)
            {
                MessageBox.Show("Şifreler eşleşmiyor.");
                return;
            }

            try
            {
                using (SQLiteConnection connection =
                       Veritabani.BaglantiOlustur())
                {
                    connection.Open();

                    using (SQLiteCommand cmd = new SQLiteCommand())
                    {
                        cmd.Connection = connection;

                        cmd.CommandText = @"INSERT INTO Personeller
                    (Ad, Soyad, KullaniciAdi, SifreHash)
                    VALUES (@ad, @soyad, @kullaniciAdi, @sifre)
                    ON CONFLICT(KullaniciAdi) DO NOTHING";

                        cmd.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());

                        cmd.Parameters.AddWithValue("@kullaniciAdi",
                            txtKullaniciAdi.Text.Trim());

                        cmd.Parameters.AddWithValue("@sifre",
                            Veritabani.SifreHashOlustur(txtSifre.Text));

                        int sonuc = cmd.ExecuteNonQuery();

                        if (sonuc == 0)
                        {
                            MessageBox.Show("Bu kullanıcı adı zaten mevcut.");
                            return;
                        }
                    }

                    connection.Close();
                }

                MessageBox.Show("Personel kaydı başarıyla oluşturuldu.");
                this.Close();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
