namespace KargoGO_otomasyonu
{
    partial class FrmKargotakip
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmKargotakip));
            pictureBox1 = new PictureBox();
            lblBaslik = new Label();
            btnGeri = new Button();
            grpSorgulama = new GroupBox();
            label1 = new Label();
            btnSorgula = new Button();
            txtTakipNo = new TextBox();
            grpBilgiler = new GroupBox();
            lblDurum = new Label();
            lblUcret = new Label();
            lblAgirlik = new Label();
            lblTarih = new Label();
            lblAdres = new Label();
            lblSehir = new Label();
            lblTelefon = new Label();
            lblAlici = new Label();
            lblGonderen = new Label();
            lblTakipNo = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnTemizle = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            grpSorgulama.SuspendLayout();
            grpBilgiler.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(702, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(75, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.Location = new Point(297, 36);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(181, 41);
            lblBaslik.TabIndex = 4;
            lblBaslik.Text = "Kargo Takip";
            // 
            // btnGeri
            // 
            btnGeri.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGeri.Location = new Point(24, 36);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(66, 38);
            btnGeri.TabIndex = 5;
            btnGeri.Text = "<- Geri";
            btnGeri.UseVisualStyleBackColor = true;
            btnGeri.Click += btnGeri_Click;
            // 
            // grpSorgulama
            // 
            grpSorgulama.Controls.Add(label1);
            grpSorgulama.Controls.Add(btnSorgula);
            grpSorgulama.Controls.Add(txtTakipNo);
            grpSorgulama.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            grpSorgulama.Location = new Point(24, 105);
            grpSorgulama.Name = "grpSorgulama";
            grpSorgulama.Size = new Size(753, 125);
            grpSorgulama.TabIndex = 6;
            grpSorgulama.TabStop = false;
            grpSorgulama.Text = "Kargo Sorgulama";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(16, 35);
            label1.Name = "label1";
            label1.Size = new Size(117, 21);
            label1.TabIndex = 2;
            label1.Text = "Takip Numarası";
            // 
            // btnSorgula
            // 
            btnSorgula.BackColor = Color.FromArgb(255, 128, 0);
            btnSorgula.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSorgula.ForeColor = Color.White;
            btnSorgula.Location = new Point(576, 62);
            btnSorgula.Name = "btnSorgula";
            btnSorgula.Size = new Size(154, 33);
            btnSorgula.TabIndex = 1;
            btnSorgula.Text = "Sorgula";
            btnSorgula.UseVisualStyleBackColor = false;
            btnSorgula.Click += btnSorgula_Click;
            // 
            // txtTakipNo
            // 
            txtTakipNo.Location = new Point(16, 59);
            txtTakipNo.Name = "txtTakipNo";
            txtTakipNo.Size = new Size(554, 36);
            txtTakipNo.TabIndex = 0;
            // 
            // grpBilgiler
            // 
            grpBilgiler.Controls.Add(lblDurum);
            grpBilgiler.Controls.Add(lblUcret);
            grpBilgiler.Controls.Add(lblAgirlik);
            grpBilgiler.Controls.Add(lblTarih);
            grpBilgiler.Controls.Add(lblAdres);
            grpBilgiler.Controls.Add(lblSehir);
            grpBilgiler.Controls.Add(lblTelefon);
            grpBilgiler.Controls.Add(lblAlici);
            grpBilgiler.Controls.Add(lblGonderen);
            grpBilgiler.Controls.Add(lblTakipNo);
            grpBilgiler.Controls.Add(label11);
            grpBilgiler.Controls.Add(label10);
            grpBilgiler.Controls.Add(label9);
            grpBilgiler.Controls.Add(label8);
            grpBilgiler.Controls.Add(label7);
            grpBilgiler.Controls.Add(label6);
            grpBilgiler.Controls.Add(label5);
            grpBilgiler.Controls.Add(label4);
            grpBilgiler.Controls.Add(label3);
            grpBilgiler.Controls.Add(label2);
            grpBilgiler.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            grpBilgiler.Location = new Point(24, 236);
            grpBilgiler.Name = "grpBilgiler";
            grpBilgiler.Size = new Size(752, 399);
            grpBilgiler.TabIndex = 7;
            grpBilgiler.TabStop = false;
            grpBilgiler.Text = "Kargo Bilgileri";
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDurum.Location = new Point(210, 356);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(62, 21);
            lblDurum.TabIndex = 19;
            lblDurum.Text = "label21";
            lblDurum.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUcret
            // 
            lblUcret.AutoSize = true;
            lblUcret.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUcret.Location = new Point(210, 323);
            lblUcret.Name = "lblUcret";
            lblUcret.Size = new Size(62, 21);
            lblUcret.TabIndex = 18;
            lblUcret.Text = "label20";
            // 
            // lblAgirlik
            // 
            lblAgirlik.AutoSize = true;
            lblAgirlik.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAgirlik.Location = new Point(210, 290);
            lblAgirlik.Name = "lblAgirlik";
            lblAgirlik.Size = new Size(62, 21);
            lblAgirlik.TabIndex = 17;
            lblAgirlik.Text = "label19";
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTarih.Location = new Point(210, 259);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(62, 21);
            lblTarih.TabIndex = 16;
            lblTarih.Text = "label18";
            // 
            // lblAdres
            // 
            lblAdres.AutoSize = true;
            lblAdres.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAdres.Location = new Point(210, 223);
            lblAdres.Name = "lblAdres";
            lblAdres.Size = new Size(62, 21);
            lblAdres.TabIndex = 15;
            lblAdres.Text = "label17";
            // 
            // lblSehir
            // 
            lblSehir.AutoSize = true;
            lblSehir.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSehir.Location = new Point(210, 188);
            lblSehir.Name = "lblSehir";
            lblSehir.Size = new Size(62, 21);
            lblSehir.TabIndex = 14;
            lblSehir.Text = "label16";
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTelefon.Location = new Point(210, 153);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(62, 21);
            lblTelefon.TabIndex = 13;
            lblTelefon.Text = "label15";
            // 
            // lblAlici
            // 
            lblAlici.AutoSize = true;
            lblAlici.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAlici.Location = new Point(210, 117);
            lblAlici.Name = "lblAlici";
            lblAlici.Size = new Size(62, 21);
            lblAlici.TabIndex = 12;
            lblAlici.Text = "label14";
            // 
            // lblGonderen
            // 
            lblGonderen.AutoSize = true;
            lblGonderen.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblGonderen.Location = new Point(210, 78);
            lblGonderen.Name = "lblGonderen";
            lblGonderen.Size = new Size(62, 21);
            lblGonderen.TabIndex = 11;
            lblGonderen.Text = "label13";
            // 
            // lblTakipNo
            // 
            lblTakipNo.AutoSize = true;
            lblTakipNo.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTakipNo.Location = new Point(210, 40);
            lblTakipNo.Name = "lblTakipNo";
            lblTakipNo.Size = new Size(62, 21);
            lblTakipNo.TabIndex = 10;
            lblTakipNo.Text = "label12";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label11.Location = new Point(16, 356);
            label11.Name = "label11";
            label11.Size = new Size(170, 21);
            label11.TabIndex = 9;
            label11.Text = "Güncel Kargo Durumu:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label10.Location = new Point(23, 323);
            label10.Name = "label10";
            label10.Size = new Size(166, 21);
            label10.TabIndex = 8;
            label10.Text = "Kargo Ücreti                :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label9.Location = new Point(23, 290);
            label9.Name = "label9";
            label9.Size = new Size(167, 21);
            label9.TabIndex = 7;
            label9.Text = "Ağırlık                           :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label8.Location = new Point(23, 259);
            label8.Name = "label8";
            label8.Size = new Size(168, 21);
            label8.TabIndex = 6;
            label8.Text = "Gönderim Tarihi          :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label7.Location = new Point(23, 223);
            label7.Name = "label7";
            label7.Size = new Size(176, 21);
            label7.TabIndex = 5;
            label7.Text = "Adres                             : ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label6.Location = new Point(23, 188);
            label6.Name = "label6";
            label6.Size = new Size(171, 21);
            label6.TabIndex = 4;
            label6.Text = "Şehir                              :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(23, 153);
            label5.Name = "label5";
            label5.Size = new Size(171, 21);
            label5.TabIndex = 3;
            label5.Text = "Telefon                          :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(23, 117);
            label4.Name = "label4";
            label4.Size = new Size(168, 21);
            label4.TabIndex = 2;
            label4.Text = "Alıcı                               :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(23, 78);
            label3.Name = "label3";
            label3.Size = new Size(170, 21);
            label3.TabIndex = 1;
            label3.Text = "Gönderen                     :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(23, 40);
            label2.Name = "label2";
            label2.Size = new Size(172, 21);
            label2.TabIndex = 0;
            label2.Text = "Takip numarası             :";
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.FromArgb(255, 128, 0);
            btnTemizle.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(22, 641);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(754, 59);
            btnTemizle.TabIndex = 8;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // FrmKargotakip
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 717);
            Controls.Add(btnTemizle);
            Controls.Add(grpBilgiler);
            Controls.Add(grpSorgulama);
            Controls.Add(btnGeri);
            Controls.Add(lblBaslik);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "FrmKargotakip";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmKargotakip";
            Load += FrmKargotakip_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            grpSorgulama.ResumeLayout(false);
            grpSorgulama.PerformLayout();
            grpBilgiler.ResumeLayout(false);
            grpBilgiler.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblBaslik;
        private Button btnGeri;
        private GroupBox grpSorgulama;
        private Label label1;
        private Button btnSorgula;
        private TextBox txtTakipNo;
        private GroupBox grpBilgiler;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label11;
        private Label lblTakipNo;
        private Label lblGonderen;
        private Label lblAlici;
        private Label lblTelefon;
        private Label lblSehir;
        private Label lblAdres;
        private Label lblTarih;
        private Label lblAgirlik;
        private Label lblUcret;
        private Label lblDurum;
        private Button btnTemizle;
    }
}