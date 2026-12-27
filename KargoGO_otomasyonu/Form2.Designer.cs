namespace KargoGO_otomasyonu
{
    partial class FrmKayitOl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmKayitOl));
            pbLogo = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            chkSifreGoster = new CheckBox();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            txtSifreTekrar = new TextBox();
            btnKayitOl = new Button();
            btnGeri = new Button();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // pbLogo
            // 
            pbLogo.Image = (Image)resources.GetObject("pbLogo.Image");
            pbLogo.Location = new Point(284, 31);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(150, 150);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 0;
            pbLogo.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label1.Location = new Point(188, 194);
            label1.Name = "label1";
            label1.Size = new Size(129, 24);
            label1.TabIndex = 1;
            label1.Text = "Ad                  :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label2.Location = new Point(188, 229);
            label2.Name = "label2";
            label2.Size = new Size(131, 24);
            label2.TabIndex = 2;
            label2.Text = "Soyad             :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label3.Location = new Point(188, 263);
            label3.Name = "label3";
            label3.Size = new Size(130, 24);
            label3.TabIndex = 3;
            label3.Text = "Kullancı Adı   :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label4.Location = new Point(188, 301);
            label4.Name = "label4";
            label4.Size = new Size(133, 24);
            label4.TabIndex = 4;
            label4.Text = "Şifre                :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label5.Location = new Point(188, 338);
            label5.Name = "label5";
            label5.Size = new Size(130, 24);
            label5.TabIndex = 5;
            label5.Text = "Şifre Tekrar    :";
            // 
            // chkSifreGoster
            // 
            chkSifreGoster.AutoSize = true;
            chkSifreGoster.Font = new Font("Calibri", 10.2F, FontStyle.Bold);
            chkSifreGoster.Location = new Point(368, 371);
            chkSifreGoster.Name = "chkSifreGoster";
            chkSifreGoster.Size = new Size(139, 25);
            chkSifreGoster.TabIndex = 6;
            chkSifreGoster.Text = "Şifreleri Göster";
            chkSifreGoster.UseVisualStyleBackColor = true;
            chkSifreGoster.CheckedChanged += chkSifreGoster_CheckedChanged;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(331, 197);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(176, 27);
            txtAd.TabIndex = 7;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(331, 230);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(176, 27);
            txtSoyad.TabIndex = 8;
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(331, 263);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(176, 27);
            txtKullaniciAdi.TabIndex = 9;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(331, 301);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(176, 27);
            txtSifre.TabIndex = 10;
            // 
            // txtSifreTekrar
            // 
            txtSifreTekrar.Location = new Point(331, 338);
            txtSifreTekrar.Name = "txtSifreTekrar";
            txtSifreTekrar.Size = new Size(176, 27);
            txtSifreTekrar.TabIndex = 11;
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.FromArgb(255, 128, 0);
            btnKayitOl.Font = new Font("Calibri", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKayitOl.ForeColor = Color.White;
            btnKayitOl.Location = new Point(188, 402);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(319, 75);
            btnKayitOl.TabIndex = 12;
            btnKayitOl.Text = "Kayıt Ol";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // btnGeri
            // 
            btnGeri.Location = new Point(-1, 1);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(77, 63);
            btnGeri.TabIndex = 13;
            btnGeri.Text = "geri";
            btnGeri.UseVisualStyleBackColor = true;
            btnGeri.Click += btnGeri_Click;
            // 
            // FrmKayitOl
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            ClientSize = new Size(732, 553);
            Controls.Add(btnGeri);
            Controls.Add(btnKayitOl);
            Controls.Add(txtSifreTekrar);
            Controls.Add(txtSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(chkSifreGoster);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pbLogo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmKayitOl";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personel Kayıt";
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbLogo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private CheckBox chkSifreGoster;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private TextBox txtSifreTekrar;
        private Button btnKayitOl;
        private Button btnGeri;
    }
}