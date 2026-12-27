using System.Data.SQLite;
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KargoGO_otomasyonu
{
    public partial class FrmRaporlar : Form
    {
        public FrmRaporlar()
        {
            InitializeComponent();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void RaporlariGetir()
        {
            int toplamKargo = 0;
            int subede = 0;
            int yolda = 0;
            int dagitimda = 0;
            int teslimEdildi = 0;

            decimal toplamUcret = 0;

            try
            {
                using (SQLiteConnection connection =
                       Veritabani.BaglantiOlustur())
                {
                    connection.Open();

                    using (SQLiteCommand cmd = new SQLiteCommand())
                    {
                        cmd.Connection = connection;

                        cmd.CommandText = @"SELECT Durum, Ucret FROM Kargolar";

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                toplamKargo++;

                                toplamUcret += Convert.ToDecimal(reader["Ucret"]);

                                string durum = reader["Durum"].ToString();

                                switch (durum)
                                {
                                    case "Şubede":
                                        subede++;
                                        break;

                                    case "Yolda":
                                        yolda++;
                                        break;

                                    case "Dağıtımda":
                                        dagitimda++;
                                        break;

                                    case "Teslim edildi":
                                        teslimEdildi++;
                                        break;
                                }
                            }
                        }
                    }

                    connection.Close();
                }

                lblToplamKargo.Text = toplamKargo.ToString();
                lblToplamUcret.Text = toplamUcret.ToString("N2") + " TL";

                lblSubede.Text = subede.ToString();
                lblYolda.Text = yolda.ToString();
                lblDagitimda.Text = dagitimda.ToString();
                lblTeslimEdildi.Text = teslimEdildi.ToString();

                GrafikleriOlustur(subede, yolda, dagitimda, teslimEdildi);
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
        private void GrafikleriOlustur(
    int subede, int yolda, int dagitimda, int teslimEdildi)
        {
            chartKargolar.Series[0].Points.Clear();

            chartKargolar.Series[0].ChartType = SeriesChartType.Column;

            chartKargolar.Series[0].Color = Color.FromArgb(255, 105, 0);

            chartKargolar.Series[0].IsValueShownAsLabel = true;

            chartKargolar.Series[0].IsVisibleInLegend = false;

            chartKargolar.Series[0].IsXValueIndexed = true;

            chartKargolar.Series[0].Points.AddXY(1, subede);
            chartKargolar.Series[0].Points[0].AxisLabel = "Şubede";

            chartKargolar.Series[0].Points.AddXY(2, yolda);
            chartKargolar.Series[0].Points[1].AxisLabel = "Yolda";

            chartKargolar.Series[0].Points.AddXY(3, dagitimda);
            chartKargolar.Series[0].Points[2].AxisLabel = "Dağıtımda";

            chartKargolar.Series[0].Points.AddXY(4, teslimEdildi);
            chartKargolar.Series[0].Points[3].AxisLabel = "Teslim edildi";

            chartKargolar.ChartAreas[0].AxisX.Interval = 1;

            chartKargolar.ChartAreas[0].AxisY.Minimum = 0;
            chartKargolar.ChartAreas[0].AxisY.Interval = 1;
            chartKargolar.ChartAreas[0].AxisY.LabelStyle.Format = "0";
        }

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            RaporlariGetir();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            RaporlariGetir();
        }

        private void btnRaporKaydet_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Metin Dosyası (*.txt)|*.txt";

            saveFileDialog1.FileName = "KargoGO_Rapor_" +
                                       DateTime.Now.ToString("yyyy-MM-dd") + ".txt";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter writer =
                           new StreamWriter(saveFileDialog1.FileName))
                    {
                        writer.WriteLine("KARGOGO - KARGO RAPORU");
                        writer.WriteLine("--------------------------");

                        writer.WriteLine("Tarih: " + DateTime.Now);

                        writer.WriteLine("Toplam Kargo: " + lblToplamKargo.Text);
                        writer.WriteLine("Şubede: " + lblSubede.Text);
                        writer.WriteLine("Yolda: " + lblYolda.Text);
                        writer.WriteLine("Dağıtımda: " + lblDagitimda.Text);
                        writer.WriteLine("Teslim Edildi: " + lblTeslimEdildi.Text);

                        writer.WriteLine("Toplam Ücret: " + lblToplamUcret.Text);

                        writer.WriteLine("--------------------------");
                    }

                    MessageBox.Show("Rapor başarıyla kaydedildi.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya hatası: " + ex.Message);
                }
            }
        }
    }
}
