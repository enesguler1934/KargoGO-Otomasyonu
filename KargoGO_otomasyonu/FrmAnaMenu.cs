using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KargoGO_otomasyonu
{
    public partial class FrmAnaMenu : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int PersonelID { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PersonelAdSoyad { get; set; } = "";

        public FrmAnaMenu()
        {
            InitializeComponent();
        }

        private void lblHosGeldiniz_Click(object sender, EventArgs e)
        {

        }

        private void lblTarihSaat_Click(object sender, EventArgs e)
        {

        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)
        {
            lblHosGeldiniz.Text = "Hoş geldiniz, " + PersonelAdSoyad;

            lblTarihSaat.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTarihSaat.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        private void btnYeniKargo_Click(object sender, EventArgs e)
        {
            using (FrmKargoKayit frm = new FrmKargoKayit())
            {
                frm.PersonelID = PersonelID;
                frm.ShowDialog();
            }

        }

        private void btnKargoYonetim_Click(object sender, EventArgs e)
        {
            using (FrmKargoYonetim frm = new FrmKargoYonetim())
            {
                frm.ShowDialog();
            }

        }

        private void btnKargoTakip_Click(object sender, EventArgs e)
        {
            using (FrmKargotakip frm = new FrmKargotakip())
            {
                frm.ShowDialog();
            }
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            using (FrmRaporlar frm = new FrmRaporlar())
            {
                frm.ShowDialog();
            }
        }

        private void btnOturumKapat_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show(
        "Oturumu kapatmak istediğinizden emin misiniz?",
        "Oturumu Kapat",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private void kargoİşlemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void yeniKarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnYeniKargo.PerformClick();
        }

        private void kargoYönetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnKargoYonetim.PerformClick();
        }

        private void kargoTakipToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnKargoTakip.PerformClick();
        }

        private void istatisliklerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnRaporlar.PerformClick();
        }

        private void oturumuKapatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnOturumKapat.PerformClick();
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show(
    "Programdan çıkmak istiyor musunuz?",
    "Çıkış",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}