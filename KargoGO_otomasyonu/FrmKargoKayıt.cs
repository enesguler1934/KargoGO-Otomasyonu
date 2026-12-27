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
    public partial class FrmKargoKayit : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int PersonelID { get; set; }

        public FrmKargoKayit()
        {
            InitializeComponent();

            nudAgirlik.TextChanged += nudAgirlik_TextChanged;
        }

        private void nudAgirlik_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(nudAgirlik.Text, out decimal agirlik))
            {
                if (agirlik >= nudAgirlik.Minimum &&
                    agirlik <= nudAgirlik.Maximum)
                {
                    decimal ucret = 50 + (agirlik * 20);

                    lblUcret.Text = ucret.ToString("N2") + " TL";
                }
            }
        }
        private void nudAgirlik_ValueChanged(object? sender, EventArgs e)
        {
            UcretHesapla();
        }

        private void FrmKargoKayit_Load(object sender, EventArgs e)
        {
            cmbSehir.Items.Clear();

            cmbSehir.Items.AddRange(new string[]
            {
        "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı",
        "Amasya", "Ankara", "Antalya", "Artvin",
        "Aydın", "Balıkesir", "Bilecik", "Bingöl",
        "Bitlis", "Bolu", "Burdur", "Bursa",
        "Çanakkale", "Çankırı", "Çorum", "Denizli",
        "Diyarbakır", "Edirne", "Elazığ", "Erzincan",
        "Erzurum", "Eskişehir", "Gaziantep", "Giresun",
        "Gümüşhane", "Hakkari", "Hatay", "Isparta",
        "Mersin", "İstanbul", "İzmir", "Kars",
        "Kastamonu", "Kayseri", "Kırklareli", "Kırşehir",
        "Kocaeli", "Konya", "Kütahya", "Malatya",
        "Manisa", "Kahramanmaraş", "Mardin", "Muğla",
        "Muş", "Nevşehir", "Niğde", "Ordu",
        "Rize", "Sakarya", "Samsun", "Siirt",
        "Sinop", "Sivas", "Tekirdağ", "Tokat",
        "Trabzon", "Tunceli", "Şanlıurfa", "Uşak",
        "Van", "Yozgat", "Zonguldak", "Aksaray",
        "Bayburt", "Karaman", "Kırıkkale", "Batman",
        "Şırnak", "Bartın", "Ardahan", "Iğdır",
        "Yalova", "Karabük", "Kilis", "Osmaniye",
        "Düzce"
            });

            cmbSehir.Sorted = true;

            FormuTemizle();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void TakipNoOlustur()
        {
            txtTakipNo.Text = "KG" +
                Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();
        }
        private decimal UcretHesapla()
        {
            decimal agirlik = nudAgirlik.Value;

            decimal ucret = 50 + (agirlik * 20);

            lblUcret.Text = ucret.ToString("N2") + " TL";

            return ucret;
        }

        
        private void FormuTemizle()
        {
            txtGonderen.Clear();
            txtAlici.Clear();
            txtTelefon.Clear();
            txtAdres.Clear();

            cmbSehir.SelectedIndex = -1;

            nudAgirlik.Value = 1;
            dtpTarih.Value = DateTime.Today;

            lblDurum.Text = "Şubede";

            TakipNoOlustur();
            UcretHesapla();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGonderen.Text) ||
        string.IsNullOrWhiteSpace(txtAlici.Text) ||
        string.IsNullOrWhiteSpace(txtTelefon.Text) ||
        string.IsNullOrWhiteSpace(txtAdres.Text) ||
        cmbSehir.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }

            if (nudAgirlik.Value <= 0)
            {
                MessageBox.Show("Kargo ağırlığı sıfırdan büyük olmalıdır.");
                return;
            }

            if (PersonelID <= 0)
            {
                MessageBox.Show("Personel bilgisi bulunamadı.");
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

                        cmd.CommandText = @"
                    INSERT INTO Kargolar
                    (TakipNo, Gonderen, Alici, Telefon,
                    Sehir, Adres, Agirlik, Ucret,
                    KayitTarihi, Durum, PersonelID)
                    VALUES
                    (@takipNo, @gonderen, @alici, @telefon,
                    @sehir, @adres, @agirlik, @ucret,
                    @tarih, @durum, @personelID)";

                        cmd.Parameters.AddWithValue(
                            "@takipNo", txtTakipNo.Text);

                        cmd.Parameters.AddWithValue(
                            "@gonderen", txtGonderen.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@alici", txtAlici.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@telefon", txtTelefon.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@sehir", cmbSehir.Text);

                        cmd.Parameters.AddWithValue(
                            "@adres", txtAdres.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@agirlik", Convert.ToDouble(nudAgirlik.Value));

                        cmd.Parameters.AddWithValue(
                            "@ucret", Convert.ToDouble(UcretHesapla()));

                        cmd.Parameters.AddWithValue(
                            "@tarih", dtpTarih.Value.ToString("yyyy-MM-dd"));

                        cmd.Parameters.AddWithValue(
                            "@durum", "Şubede");

                        cmd.Parameters.AddWithValue(
                            "@personelID", PersonelID);

                        cmd.ExecuteNonQuery();
                    }

                    connection.Close();
                }

                MessageBox.Show(
                    "Kargo başarıyla kaydedildi.\nTakip No: " +
                    txtTakipNo.Text);

                FormuTemizle();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
