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
    public partial class FrmKargotakip : Form
    {
        public FrmKargotakip()
        {
            InitializeComponent();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void BilgileriTemizle()
        {
            lblTakipNo.Text = "-";
            lblGonderen.Text = "-";
            lblAlici.Text = "-";
            lblTelefon.Text = "-";
            lblSehir.Text = "-";
            lblAdres.Text = "-";
            lblTarih.Text = "-";
            lblAgirlik.Text = "-";
            lblUcret.Text = "-";
            lblDurum.Text = "-";
        }

        private void FrmKargotakip_Load(object sender, EventArgs e)
        {
            BilgileriTemizle();
        }

        private void btnSorgula_Click(object sender, EventArgs e)
        {
            BilgileriTemizle();

            if (string.IsNullOrWhiteSpace(txtTakipNo.Text))
            {
                MessageBox.Show("Lütfen takip numarası giriniz.");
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

                        cmd.CommandText = @"SELECT * FROM Kargolar
                    WHERE TakipNo = @takipNo";

                        cmd.Parameters.AddWithValue("@takipNo",
                            txtTakipNo.Text.Trim().ToUpperInvariant());

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblTakipNo.Text = reader["TakipNo"].ToString();

                                lblGonderen.Text = reader["Gonderen"].ToString();

                                lblAlici.Text = reader["Alici"].ToString();

                                lblTelefon.Text = reader["Telefon"].ToString();

                                lblSehir.Text = reader["Sehir"].ToString();

                                lblAdres.Text = reader["Adres"].ToString();

                                lblTarih.Text = reader["KayitTarihi"].ToString();

                                lblAgirlik.Text =
                                    Convert.ToDouble(reader["Agirlik"])
                                    .ToString("N2") + " kg";

                                lblUcret.Text =
                                    Convert.ToDouble(reader["Ucret"])
                                    .ToString("N2") + " TL";

                                lblDurum.Text = reader["Durum"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Aradığınız kargo bulunamadı.");
                            }
                        }
                    }

                    connection.Close();
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtTakipNo.Clear();
            BilgileriTemizle();
        }
    }
}
