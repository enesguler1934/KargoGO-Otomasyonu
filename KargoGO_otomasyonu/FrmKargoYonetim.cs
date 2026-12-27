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
    public partial class FrmKargoYonetim : Form
    {
        public FrmKargoYonetim()
        {
            InitializeComponent();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void KargolariListele(string takipNo = "")
        {
            lvKargolar.Items.Clear();

            try
            {
                using (SQLiteConnection connection =
                       Veritabani.BaglantiOlustur())
                {
                    connection.Open();

                    using (SQLiteCommand cmd = new SQLiteCommand())
                    {
                        cmd.Connection = connection;

                        cmd.CommandText = "SELECT * FROM Kargolar";

                        if (takipNo != "")
                        {
                            cmd.CommandText += " WHERE TakipNo = @takipNo";

                            cmd.Parameters.AddWithValue("@takipNo", takipNo);
                        }

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(
                                    reader["TakipNo"].ToString());

                                item.SubItems.Add(reader["Gonderen"].ToString());
                                item.SubItems.Add(reader["Alici"].ToString());
                                item.SubItems.Add(reader["Sehir"].ToString());

                                item.SubItems.Add(
                                    Convert.ToDouble(reader["Ucret"]).ToString("N2")
                                    + " TL");

                                item.SubItems.Add(reader["Durum"].ToString());

                                lvKargolar.Items.Add(item);
                            }
                        }
                    }

                    connection.Close();
                }

                lblToplamKargo.Text = "Listelenen kargo sayısı: " +
                                      lvKargolar.Items.Count;
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void FrmKargoYonetim_Load(object sender, EventArgs e)
        {

            cmbDurum.Items.Clear();

            cmbDurum.Items.Add("Şubede");
            cmbDurum.Items.Add("Yolda");
            cmbDurum.Items.Add("Dağıtımda");
            cmbDurum.Items.Add("Teslim edildi");

            KargolariListele();

        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArama.Text))
            {
                MessageBox.Show("Lütfen takip numarası giriniz.");
                return;
            }

            KargolariListele(txtArama.Text.Trim().ToUpperInvariant());

            if (lvKargolar.Items.Count == 0)
            {
                MessageBox.Show("Aradığınız kargo bulunamadı.");
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            txtArama.Clear();
            KargolariListele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (lvKargolar.SelectedItems.Count == 0)
            {
                MessageBox.Show("Lütfen bir kargo seçiniz.");
                return;
            }

            if (cmbDurum.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen yeni durum seçiniz.");
                return;
            }

            string takipNo = lvKargolar.SelectedItems[0].Text;

            try
            {
                using (SQLiteConnection connection =
                       Veritabani.BaglantiOlustur())
                {
                    connection.Open();

                    using (SQLiteCommand cmd = new SQLiteCommand())
                    {
                        cmd.Connection = connection;

                        cmd.CommandText = @"UPDATE Kargolar
                    SET Durum = @durum
                    WHERE TakipNo = @takipNo";

                        cmd.Parameters.AddWithValue("@durum", cmbDurum.Text);
                        cmd.Parameters.AddWithValue("@takipNo", takipNo);

                        cmd.ExecuteNonQuery();
                    }

                    connection.Close();
                }

                MessageBox.Show("Kargo durumu güncellendi.");

                txtArama.Clear();
                KargolariListele();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (lvKargolar.SelectedItems.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek kargoyu seçiniz.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Seçili kargoyu silmek istediğinizden emin misiniz?",
                "Kargo Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (sonuc != DialogResult.Yes)
            {
                return;
            }

            string takipNo = lvKargolar.SelectedItems[0].Text;

            try
            {
                using (SQLiteConnection connection =
                       Veritabani.BaglantiOlustur())
                {
                    connection.Open();

                    using (SQLiteCommand cmd = new SQLiteCommand())
                    {
                        cmd.Connection = connection;

                        cmd.CommandText = @"DELETE FROM Kargolar
                    WHERE TakipNo = @takipNo";

                        cmd.Parameters.AddWithValue("@takipNo", takipNo);

                        cmd.ExecuteNonQuery();
                    }

                    connection.Close();
                }

                MessageBox.Show("Kargo başarıyla silindi.");

                txtArama.Clear();
                KargolariListele();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
