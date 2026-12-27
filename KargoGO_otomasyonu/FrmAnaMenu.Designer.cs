namespace KargoGO_otomasyonu
{
    partial class FrmAnaMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAnaMenu));
            pbLogo = new PictureBox();
            lblBaslik = new Label();
            lblHosGeldiniz = new Label();
            btnYeniKargo = new Button();
            btnKargoYonetim = new Button();
            btnKargoTakip = new Button();
            btnRaporlar = new Button();
            btnOturumKapat = new Button();
            menuStrip1 = new MenuStrip();
            kargoİşlemleriToolStripMenuItem = new ToolStripMenuItem();
            yeniKarToolStripMenuItem = new ToolStripMenuItem();
            kargoYönetimiToolStripMenuItem = new ToolStripMenuItem();
            kargoTakipToolStripMenuItem = new ToolStripMenuItem();
            raporlarToolStripMenuItem = new ToolStripMenuItem();
            istatisliklerToolStripMenuItem = new ToolStripMenuItem();
            oturumToolStripMenuItem = new ToolStripMenuItem();
            oturumuKapatToolStripMenuItem = new ToolStripMenuItem();
            çıkışToolStripMenuItem = new ToolStripMenuItem();
            timer1 = new System.Windows.Forms.Timer(components);
            lblTarihSaat = new Label();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // pbLogo
            // 
            pbLogo.BackColor = SystemColors.Control;
            pbLogo.Image = (Image)resources.GetObject("pbLogo.Image");
            pbLogo.Location = new Point(77, 28);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(150, 150);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 0;
            pbLogo.TabStop = false;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Calibri", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.Location = new Point(233, 39);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(351, 35);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "KargoGO Otomasyon Sistemi";
            // 
            // lblHosGeldiniz
            // 
            lblHosGeldiniz.AutoSize = true;
            lblHosGeldiniz.Location = new Point(238, 74);
            lblHosGeldiniz.Name = "lblHosGeldiniz";
            lblHosGeldiniz.Size = new Size(92, 20);
            lblHosGeldiniz.TabIndex = 2;
            lblHosGeldiniz.Text = "Hoş geldiniz";
            lblHosGeldiniz.Click += lblHosGeldiniz_Click;
            // 
            // btnYeniKargo
            // 
            btnYeniKargo.BackColor = Color.FromArgb(255, 128, 0);
            btnYeniKargo.FlatStyle = FlatStyle.Flat;
            btnYeniKargo.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnYeniKargo.ForeColor = Color.White;
            btnYeniKargo.Location = new Point(77, 184);
            btnYeniKargo.Name = "btnYeniKargo";
            btnYeniKargo.Size = new Size(333, 141);
            btnYeniKargo.TabIndex = 3;
            btnYeniKargo.Text = "Yeni Kargo Kaydı";
            btnYeniKargo.UseVisualStyleBackColor = false;
            btnYeniKargo.Click += btnYeniKargo_Click;
            // 
            // btnKargoYonetim
            // 
            btnKargoYonetim.BackColor = Color.FromArgb(255, 128, 0);
            btnKargoYonetim.FlatStyle = FlatStyle.Flat;
            btnKargoYonetim.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            btnKargoYonetim.ForeColor = Color.White;
            btnKargoYonetim.Location = new Point(425, 184);
            btnKargoYonetim.Name = "btnKargoYonetim";
            btnKargoYonetim.Size = new Size(306, 141);
            btnKargoYonetim.TabIndex = 4;
            btnKargoYonetim.Text = "Kargo Yönetimi";
            btnKargoYonetim.UseVisualStyleBackColor = false;
            btnKargoYonetim.Click += btnKargoYonetim_Click;
            // 
            // btnKargoTakip
            // 
            btnKargoTakip.BackColor = Color.FromArgb(255, 128, 0);
            btnKargoTakip.FlatStyle = FlatStyle.Flat;
            btnKargoTakip.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            btnKargoTakip.ForeColor = Color.White;
            btnKargoTakip.Location = new Point(77, 331);
            btnKargoTakip.Name = "btnKargoTakip";
            btnKargoTakip.Size = new Size(333, 141);
            btnKargoTakip.TabIndex = 5;
            btnKargoTakip.Text = "Kargo Takip";
            btnKargoTakip.UseVisualStyleBackColor = false;
            btnKargoTakip.Click += btnKargoTakip_Click;
            // 
            // btnRaporlar
            // 
            btnRaporlar.BackColor = Color.FromArgb(255, 128, 0);
            btnRaporlar.FlatStyle = FlatStyle.Flat;
            btnRaporlar.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            btnRaporlar.ForeColor = Color.White;
            btnRaporlar.Location = new Point(425, 331);
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.Size = new Size(306, 141);
            btnRaporlar.TabIndex = 6;
            btnRaporlar.Text = "Raporlar ve İstatistikler";
            btnRaporlar.UseVisualStyleBackColor = false;
            btnRaporlar.Click += btnRaporlar_Click;
            // 
            // btnOturumKapat
            // 
            btnOturumKapat.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnOturumKapat.Location = new Point(591, 478);
            btnOturumKapat.Name = "btnOturumKapat";
            btnOturumKapat.Size = new Size(140, 57);
            btnOturumKapat.TabIndex = 7;
            btnOturumKapat.Text = "Oturumu Kapat";
            btnOturumKapat.UseVisualStyleBackColor = true;
            btnOturumKapat.Click += btnOturumKapat_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { kargoİşlemleriToolStripMenuItem, raporlarToolStripMenuItem, oturumToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(832, 28);
            menuStrip1.TabIndex = 8;
            menuStrip1.Text = "menuStrip1";
            // 
            // kargoİşlemleriToolStripMenuItem
            // 
            kargoİşlemleriToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { yeniKarToolStripMenuItem, kargoYönetimiToolStripMenuItem, kargoTakipToolStripMenuItem });
            kargoİşlemleriToolStripMenuItem.Name = "kargoİşlemleriToolStripMenuItem";
            kargoİşlemleriToolStripMenuItem.Size = new Size(123, 24);
            kargoİşlemleriToolStripMenuItem.Text = "Kargo İşlemleri";
            kargoİşlemleriToolStripMenuItem.Click += kargoİşlemleriToolStripMenuItem_Click;
            // 
            // yeniKarToolStripMenuItem
            // 
            yeniKarToolStripMenuItem.Name = "yeniKarToolStripMenuItem";
            yeniKarToolStripMenuItem.Size = new Size(204, 26);
            yeniKarToolStripMenuItem.Text = "Yeni Kargo Kaydı";
            yeniKarToolStripMenuItem.Click += yeniKarToolStripMenuItem_Click;
            // 
            // kargoYönetimiToolStripMenuItem
            // 
            kargoYönetimiToolStripMenuItem.Name = "kargoYönetimiToolStripMenuItem";
            kargoYönetimiToolStripMenuItem.Size = new Size(204, 26);
            kargoYönetimiToolStripMenuItem.Text = "Kargo Yönetimi";
            kargoYönetimiToolStripMenuItem.Click += kargoYönetimiToolStripMenuItem_Click;
            // 
            // kargoTakipToolStripMenuItem
            // 
            kargoTakipToolStripMenuItem.Name = "kargoTakipToolStripMenuItem";
            kargoTakipToolStripMenuItem.Size = new Size(204, 26);
            kargoTakipToolStripMenuItem.Text = "Kargo Takip";
            kargoTakipToolStripMenuItem.Click += kargoTakipToolStripMenuItem_Click;
            // 
            // raporlarToolStripMenuItem
            // 
            raporlarToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { istatisliklerToolStripMenuItem });
            raporlarToolStripMenuItem.Name = "raporlarToolStripMenuItem";
            raporlarToolStripMenuItem.Size = new Size(80, 24);
            raporlarToolStripMenuItem.Text = "Raporlar";
            // 
            // istatisliklerToolStripMenuItem
            // 
            istatisliklerToolStripMenuItem.Name = "istatisliklerToolStripMenuItem";
            istatisliklerToolStripMenuItem.Size = new Size(162, 26);
            istatisliklerToolStripMenuItem.Text = "İstatislikler";
            istatisliklerToolStripMenuItem.Click += istatisliklerToolStripMenuItem_Click;
            // 
            // oturumToolStripMenuItem
            // 
            oturumToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { oturumuKapatToolStripMenuItem, çıkışToolStripMenuItem });
            oturumToolStripMenuItem.Name = "oturumToolStripMenuItem";
            oturumToolStripMenuItem.Size = new Size(73, 24);
            oturumToolStripMenuItem.Text = "Oturum";
            // 
            // oturumuKapatToolStripMenuItem
            // 
            oturumuKapatToolStripMenuItem.Name = "oturumuKapatToolStripMenuItem";
            oturumuKapatToolStripMenuItem.Size = new Size(193, 26);
            oturumuKapatToolStripMenuItem.Text = "Oturumu Kapat";
            oturumuKapatToolStripMenuItem.Click += oturumuKapatToolStripMenuItem_Click;
            // 
            // çıkışToolStripMenuItem
            // 
            çıkışToolStripMenuItem.Name = "çıkışToolStripMenuItem";
            çıkışToolStripMenuItem.Size = new Size(193, 26);
            çıkışToolStripMenuItem.Text = "Çıkış";
            çıkışToolStripMenuItem.Click += çıkışToolStripMenuItem_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // lblTarihSaat
            // 
            lblTarihSaat.AutoSize = true;
            lblTarihSaat.Location = new Point(707, 533);
            lblTarihSaat.Name = "lblTarihSaat";
            lblTarihSaat.Size = new Size(92, 20);
            lblTarihSaat.TabIndex = 9;
            lblTarihSaat.Text = "Tarih ve Saat";
            lblTarihSaat.Click += lblTarihSaat_Click;
            // 
            // FrmAnaMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 553);
            Controls.Add(lblTarihSaat);
            Controls.Add(btnOturumKapat);
            Controls.Add(btnRaporlar);
            Controls.Add(btnKargoTakip);
            Controls.Add(btnKargoYonetim);
            Controls.Add(btnYeniKargo);
            Controls.Add(lblHosGeldiniz);
            Controls.Add(lblBaslik);
            Controls.Add(pbLogo);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "FrmAnaMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ana Menü";
            Load += FrmAnaMenu_Load;
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbLogo;
        private Label lblBaslik;
        private Label lblHosGeldiniz;
        private Button btnYeniKargo;
        private Button btnKargoYonetim;
        private Button btnKargoTakip;
        private Button btnRaporlar;
        private Button btnOturumKapat;
        private MenuStrip menuStrip1;
        private System.Windows.Forms.Timer timer1;
        private Label lblTarihSaat;
        private ToolStripMenuItem kargoİşlemleriToolStripMenuItem;
        private ToolStripMenuItem yeniKarToolStripMenuItem;
        private ToolStripMenuItem kargoYönetimiToolStripMenuItem;
        private ToolStripMenuItem kargoTakipToolStripMenuItem;
        private ToolStripMenuItem raporlarToolStripMenuItem;
        private ToolStripMenuItem istatisliklerToolStripMenuItem;
        private ToolStripMenuItem oturumToolStripMenuItem;
        private ToolStripMenuItem oturumuKapatToolStripMenuItem;
        private ToolStripMenuItem çıkışToolStripMenuItem;
    }
}