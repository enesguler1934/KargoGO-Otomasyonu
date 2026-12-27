namespace KargoGO_otomasyonu
{
    partial class FrmKargoKayit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmKargoKayit));
            pbLogo = new PictureBox();
            btnGeri = new Button();
            lblBaslik = new Label();
            grpGonderen = new GroupBox();
            txtGonderen = new TextBox();
            label2 = new Label();
            grpAlici = new GroupBox();
            cmbSehir = new ComboBox();
            label6 = new Label();
            txtAdres = new TextBox();
            label5 = new Label();
            txtTelefon = new TextBox();
            label4 = new Label();
            txtAlici = new TextBox();
            label3 = new Label();
            grpKargo = new GroupBox();
            lblDurum = new Label();
            label10 = new Label();
            nudAgirlik = new NumericUpDown();
            dtpTarih = new DateTimePicker();
            label9 = new Label();
            label8 = new Label();
            txtTakipNo = new TextBox();
            label7 = new Label();
            btnTemizle = new Button();
            btnKaydet = new Button();
            lblUcret = new Label();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            grpGonderen.SuspendLayout();
            grpAlici.SuspendLayout();
            grpKargo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAgirlik).BeginInit();
            SuspendLayout();
            // 
            // pbLogo
            // 
            pbLogo.Image = (Image)resources.GetObject("pbLogo.Image");
            pbLogo.Location = new Point(739, 9);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(75, 75);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 0;
            pbLogo.TabStop = false;
            // 
            // btnGeri
            // 
            btnGeri.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGeri.Location = new Point(22, 21);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(66, 38);
            btnGeri.TabIndex = 1;
            btnGeri.Text = "<- Geri";
            btnGeri.UseVisualStyleBackColor = true;
            btnGeri.Click += btnGeri_Click;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.Location = new Point(264, 18);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(251, 41);
            lblBaslik.TabIndex = 2;
            lblBaslik.Text = "Yeni Kargo Kaydı";
            // 
            // grpGonderen
            // 
            grpGonderen.Controls.Add(txtGonderen);
            grpGonderen.Controls.Add(label2);
            grpGonderen.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            grpGonderen.Location = new Point(22, 90);
            grpGonderen.Name = "grpGonderen";
            grpGonderen.Size = new Size(393, 353);
            grpGonderen.TabIndex = 3;
            grpGonderen.TabStop = false;
            grpGonderen.Text = "Gönderen Bilgileri";
            // 
            // txtGonderen
            // 
            txtGonderen.Location = new Point(27, 76);
            txtGonderen.Name = "txtGonderen";
            txtGonderen.Size = new Size(341, 36);
            txtGonderen.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(25, 49);
            label2.Name = "label2";
            label2.Size = new Size(75, 21);
            label2.TabIndex = 0;
            label2.Text = "Ad Soyad";
            // 
            // grpAlici
            // 
            grpAlici.Controls.Add(cmbSehir);
            grpAlici.Controls.Add(label6);
            grpAlici.Controls.Add(txtAdres);
            grpAlici.Controls.Add(label5);
            grpAlici.Controls.Add(txtTelefon);
            grpAlici.Controls.Add(label4);
            grpAlici.Controls.Add(txtAlici);
            grpAlici.Controls.Add(label3);
            grpAlici.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            grpAlici.Location = new Point(421, 90);
            grpAlici.Name = "grpAlici";
            grpAlici.Size = new Size(393, 353);
            grpAlici.TabIndex = 4;
            grpAlici.TabStop = false;
            grpAlici.Text = "Alıcı Bilgileri";
            // 
            // cmbSehir
            // 
            cmbSehir.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSehir.FormattingEnabled = true;
            cmbSehir.Location = new Point(19, 203);
            cmbSehir.Name = "cmbSehir";
            cmbSehir.Size = new Size(341, 36);
            cmbSehir.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label6.Location = new Point(19, 252);
            label6.Name = "label6";
            label6.Size = new Size(51, 21);
            label6.TabIndex = 7;
            label6.Text = "Adres";
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(19, 276);
            txtAdres.Multiline = true;
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(341, 71);
            txtAdres.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(19, 179);
            label5.Name = "label5";
            label5.Size = new Size(46, 21);
            label5.TabIndex = 5;
            label5.Text = "Şehir";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(19, 133);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(341, 36);
            txtTelefon.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(19, 109);
            label4.Name = "label4";
            label4.Size = new Size(62, 21);
            label4.TabIndex = 3;
            label4.Text = "Telefon";
            // 
            // txtAlici
            // 
            txtAlici.Location = new Point(19, 63);
            txtAlici.Name = "txtAlici";
            txtAlici.Size = new Size(341, 36);
            txtAlici.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(19, 36);
            label3.Name = "label3";
            label3.Size = new Size(75, 21);
            label3.TabIndex = 2;
            label3.Text = "Ad Soyad";
            // 
            // grpKargo
            // 
            grpKargo.Controls.Add(lblDurum);
            grpKargo.Controls.Add(label10);
            grpKargo.Controls.Add(nudAgirlik);
            grpKargo.Controls.Add(dtpTarih);
            grpKargo.Controls.Add(label9);
            grpKargo.Controls.Add(label8);
            grpKargo.Controls.Add(txtTakipNo);
            grpKargo.Controls.Add(label7);
            grpKargo.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            grpKargo.ForeColor = SystemColors.ControlText;
            grpKargo.Location = new Point(22, 449);
            grpKargo.Name = "grpKargo";
            grpKargo.Size = new Size(792, 203);
            grpKargo.TabIndex = 5;
            grpKargo.TabStop = false;
            grpKargo.Text = "Kargo Bilgileri";
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDurum.Location = new Point(424, 146);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(62, 21);
            lblDurum.TabIndex = 16;
            lblDurum.Text = "şubede";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label10.Location = new Point(424, 115);
            label10.Name = "label10";
            label10.Size = new Size(137, 21);
            label10.TabIndex = 15;
            label10.Text = "Başlangıç Durumu";
            // 
            // nudAgirlik
            // 
            nudAgirlik.DecimalPlaces = 2;
            nudAgirlik.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            nudAgirlik.Location = new Point(27, 139);
            nudAgirlik.Minimum = new decimal(new int[] { 50, 0, 0, 131072 });
            nudAgirlik.Name = "nudAgirlik";
            nudAgirlik.Size = new Size(339, 28);
            nudAgirlik.TabIndex = 14;
            nudAgirlik.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudAgirlik.ValueChanged += nudAgirlik_ValueChanged;
            // 
            // dtpTarih
            // 
            dtpTarih.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Location = new Point(418, 65);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(341, 28);
            dtpTarih.TabIndex = 13;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label9.Location = new Point(27, 115);
            label9.Name = "label9";
            label9.Size = new Size(84, 21);
            label9.TabIndex = 11;
            label9.Text = "Ağırlık (kg)";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label8.Location = new Point(418, 41);
            label8.Name = "label8";
            label8.Size = new Size(123, 21);
            label8.TabIndex = 9;
            label8.Text = "Gönderim Tarihi";
            // 
            // txtTakipNo
            // 
            txtTakipNo.Location = new Point(25, 65);
            txtTakipNo.Name = "txtTakipNo";
            txtTakipNo.ReadOnly = true;
            txtTakipNo.Size = new Size(341, 36);
            txtTakipNo.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label7.Location = new Point(25, 41);
            label7.Name = "label7";
            label7.Size = new Size(117, 21);
            label7.TabIndex = 8;
            label7.Text = "Takip Numarası";
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.FromArgb(255, 128, 0);
            btnTemizle.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(32, 695);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(383, 59);
            btnTemizle.TabIndex = 6;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(255, 128, 0);
            btnKaydet.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(431, 695);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(383, 59);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "Kargoyu Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // lblUcret
            // 
            lblUcret.AutoSize = true;
            lblUcret.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUcret.Location = new Point(724, 664);
            lblUcret.Name = "lblUcret";
            lblUcret.Size = new Size(80, 28);
            lblUcret.TabIndex = 8;
            lblUcret.Text = "0,00 TL";
            // 
            // FrmKargoKayit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(837, 819);
            Controls.Add(lblUcret);
            Controls.Add(btnKaydet);
            Controls.Add(btnTemizle);
            Controls.Add(grpKargo);
            Controls.Add(grpAlici);
            Controls.Add(grpGonderen);
            Controls.Add(lblBaslik);
            Controls.Add(btnGeri);
            Controls.Add(pbLogo);
            Name = "FrmKargoKayit";
            Text = "FrmKargoKayıt";
            Load += FrmKargoKayit_Load;
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            grpGonderen.ResumeLayout(false);
            grpGonderen.PerformLayout();
            grpAlici.ResumeLayout(false);
            grpAlici.PerformLayout();
            grpKargo.ResumeLayout(false);
            grpKargo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAgirlik).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbLogo;
        private Button btnGeri;
        private Label lblBaslik;
        private GroupBox grpGonderen;
        private TextBox txtGonderen;
        private Label label2;
        private GroupBox grpAlici;
        private ComboBox cmbSehir;
        private Label label6;
        private TextBox txtAdres;
        private Label label5;
        private TextBox txtTelefon;
        private Label label4;
        private TextBox txtAlici;
        private Label label3;
        private GroupBox grpKargo;
        private Label lblDurum;
        private Label label10;
        private NumericUpDown nudAgirlik;
        private DateTimePicker dtpTarih;
        private Label label9;
        private Label label8;
        private TextBox txtTakipNo;
        private Label label7;
        private Button btnTemizle;
        private Button btnKaydet;
        private Label lblUcret;
    }
}