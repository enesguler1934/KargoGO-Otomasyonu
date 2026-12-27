namespace KargoGO_otomasyonu
{
    partial class FrmKargoYonetim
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmKargoYonetim));
            pictureBox1 = new PictureBox();
            lblBaslik = new Label();
            btnGeri = new Button();
            grpArama = new GroupBox();
            btnListele = new Button();
            btnAra = new Button();
            txtArama = new TextBox();
            lvKargolar = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            grpDurum = new GroupBox();
            btnSil = new Button();
            btnGuncelle = new Button();
            label1 = new Label();
            cmbDurum = new ComboBox();
            lblToplamKargo = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            grpArama.SuspendLayout();
            grpDurum.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(723, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(75, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.Location = new Point(273, 36);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(232, 41);
            lblBaslik.TabIndex = 3;
            lblBaslik.Text = "Kargo Yönetimi";
            // 
            // btnGeri
            // 
            btnGeri.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGeri.Location = new Point(21, 27);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(66, 38);
            btnGeri.TabIndex = 4;
            btnGeri.Text = "<- Geri";
            btnGeri.UseVisualStyleBackColor = true;
            btnGeri.Click += btnGeri_Click;
            // 
            // grpArama
            // 
            grpArama.Controls.Add(btnListele);
            grpArama.Controls.Add(btnAra);
            grpArama.Controls.Add(txtArama);
            grpArama.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            grpArama.Location = new Point(21, 103);
            grpArama.Name = "grpArama";
            grpArama.Size = new Size(758, 97);
            grpArama.TabIndex = 5;
            grpArama.TabStop = false;
            grpArama.Text = "Kargo Arama";
            // 
            // btnListele
            // 
            btnListele.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnListele.Location = new Point(610, 35);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(141, 35);
            btnListele.TabIndex = 2;
            btnListele.Text = "Tümünü Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;
            // 
            // btnAra
            // 
            btnAra.BackColor = Color.FromArgb(255, 128, 0);
            btnAra.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnAra.ForeColor = Color.White;
            btnAra.Location = new Point(549, 35);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(55, 36);
            btnAra.TabIndex = 1;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = false;
            btnAra.Click += btnAra_Click;
            // 
            // txtArama
            // 
            txtArama.Font = new Font("Calibri", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtArama.Location = new Point(6, 38);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(537, 29);
            txtArama.TabIndex = 0;
            txtArama.Text = "takip numarasını giriniz...";
            // 
            // lvKargolar
            // 
            lvKargolar.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6 });
            lvKargolar.FullRowSelect = true;
            lvKargolar.GridLines = true;
            lvKargolar.Location = new Point(21, 206);
            lvKargolar.MultiSelect = false;
            lvKargolar.Name = "lvKargolar";
            lvKargolar.Size = new Size(762, 203);
            lvKargolar.TabIndex = 6;
            lvKargolar.UseCompatibleStateImageBehavior = false;
            lvKargolar.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Takip No";
            columnHeader1.Width = 140;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Gönderen";
            columnHeader2.Width = 140;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Alıcı";
            columnHeader3.Width = 140;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Şehir";
            columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Ücret";
            columnHeader5.Width = 90;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Durum";
            columnHeader6.Width = 150;
            // 
            // grpDurum
            // 
            grpDurum.Controls.Add(btnSil);
            grpDurum.Controls.Add(btnGuncelle);
            grpDurum.Controls.Add(label1);
            grpDurum.Controls.Add(cmbDurum);
            grpDurum.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            grpDurum.Location = new Point(25, 415);
            grpDurum.Name = "grpDurum";
            grpDurum.Size = new Size(754, 183);
            grpDurum.TabIndex = 7;
            grpDurum.TabStop = false;
            grpDurum.Text = "Kargo Durumu Güncelleme";
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.FromArgb(255, 128, 0);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(369, 111);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(354, 52);
            btnSil.TabIndex = 3;
            btnSil.Text = "Kargoyu Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.FromArgb(255, 128, 0);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.Location = new Point(16, 111);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(347, 52);
            btnGuncelle.TabIndex = 2;
            btnGuncelle.Text = "Durumu Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 63);
            label1.Name = "label1";
            label1.Size = new Size(129, 28);
            label1.TabIndex = 1;
            label1.Text = "Yeni Durum:";
            // 
            // cmbDurum
            // 
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Items.AddRange(new object[] { "Şubede ", "Yolda", "Dağıtımda ", "Teslim Edildi" });
            cmbDurum.Location = new Point(151, 60);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(572, 36);
            cmbDurum.TabIndex = 0;
            // 
            // lblToplamKargo
            // 
            lblToplamKargo.AutoSize = true;
            lblToplamKargo.Location = new Point(27, 610);
            lblToplamKargo.Name = "lblToplamKargo";
            lblToplamKargo.Size = new Size(155, 20);
            lblToplamKargo.TabIndex = 8;
            lblToplamKargo.Text = "Toplam kargo sayısı: 0";
            // 
            // FrmKargoYonetim
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(810, 648);
            Controls.Add(lblToplamKargo);
            Controls.Add(grpDurum);
            Controls.Add(lvKargolar);
            Controls.Add(grpArama);
            Controls.Add(btnGeri);
            Controls.Add(lblBaslik);
            Controls.Add(pictureBox1);
            Name = "FrmKargoYonetim";
            Text = "FrmKargoYonetim";
            Load += FrmKargoYonetim_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            grpArama.ResumeLayout(false);
            grpArama.PerformLayout();
            grpDurum.ResumeLayout(false);
            grpDurum.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblBaslik;
        private Button btnGeri;
        private GroupBox grpArama;
        private TextBox txtArama;
        private Button btnListele;
        private Button btnAra;
        private ListView lvKargolar;
        private GroupBox grpDurum;
        private Button btnSil;
        private Button btnGuncelle;
        private Label label1;
        private ComboBox cmbDurum;
        private Label lblToplamKargo;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
    }
}