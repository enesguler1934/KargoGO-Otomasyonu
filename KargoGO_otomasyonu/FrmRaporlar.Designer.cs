namespace KargoGO_otomasyonu
{
    partial class FrmRaporlar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRaporlar));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            pictureBox1 = new PictureBox();
            lblBaslik = new Label();
            btnGeri = new Button();
            label1 = new Label();
            panel1 = new Panel();
            lblToplamKargo = new Label();
            panel2 = new Panel();
            this.lblToplamUcret = new Label();
            lblUcretBaslik = new Label();
            panel3 = new Panel();
            lblSubede = new Label();
            label3 = new Label();
            panel4 = new Panel();
            lblYolda = new Label();
            label4 = new Label();
            panel5 = new Panel();
            lblDagitimda = new Label();
            label5 = new Label();
            panel6 = new Panel();
            lblTeslimEdildi = new Label();
            label6 = new Label();
            chartKargolar = new System.Windows.Forms.DataVisualization.Charting.Chart();
            btnYenile = new Button();
            btnRaporKaydet = new Button();
            saveFileDialog1 = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartKargolar).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(695, 12);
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
            lblBaslik.Location = new Point(213, 34);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(347, 41);
            lblBaslik.TabIndex = 4;
            lblBaslik.Text = "Raporlar ve İstatistikler";
            // 
            // btnGeri
            // 
            btnGeri.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGeri.Location = new Point(22, 34);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(66, 38);
            btnGeri.TabIndex = 5;
            btnGeri.Text = "<- Geri";
            btnGeri.UseVisualStyleBackColor = true;
            btnGeri.Click += btnGeri_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(114, 35);
            label1.Name = "label1";
            label1.Size = new Size(141, 28);
            label1.TabIndex = 6;
            label1.Text = "Toplam Kargo";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 128, 0);
            panel1.Controls.Add(lblToplamKargo);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(55, 95);
            panel1.Name = "panel1";
            panel1.Size = new Size(337, 139);
            panel1.TabIndex = 7;
            // 
            // lblToplamKargo
            // 
            lblToplamKargo.AutoSize = true;
            lblToplamKargo.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamKargo.ForeColor = Color.White;
            lblToplamKargo.Location = new Point(167, 72);
            lblToplamKargo.Name = "lblToplamKargo";
            lblToplamKargo.Size = new Size(20, 24);
            lblToplamKargo.TabIndex = 7;
            lblToplamKargo.Text = "0";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 128, 0);
            panel2.Controls.Add(this.lblToplamUcret);
            panel2.Controls.Add(lblUcretBaslik);
            panel2.Location = new Point(412, 95);
            panel2.Name = "panel2";
            panel2.Size = new Size(327, 139);
            panel2.TabIndex = 8;
            // 
            // lblToplamUcret
            // 
            this.lblToplamUcret.AutoSize = true;
            this.lblToplamUcret.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            this.lblToplamUcret.ForeColor = Color.White;
            this.lblToplamUcret.Location = new Point(141, 72);
            this.lblToplamUcret.Name = "lblToplamUcret";
            this.lblToplamUcret.Size = new Size(45, 24);
            this.lblToplamUcret.TabIndex = 7;
            this.lblToplamUcret.Text = "0,00";
            // 
            // lblUcretBaslik
            // 
            lblUcretBaslik.AutoSize = true;
            lblUcretBaslik.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUcretBaslik.ForeColor = Color.White;
            lblUcretBaslik.Location = new Point(53, 35);
            lblUcretBaslik.Name = "lblUcretBaslik";
            lblUcretBaslik.Size = new Size(204, 28);
            lblUcretBaslik.TabIndex = 6;
            lblUcretBaslik.Text = "Toplam Kargo Ücreti";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(lblSubede);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(59, 249);
            panel3.Name = "panel3";
            panel3.Size = new Size(152, 101);
            panel3.TabIndex = 9;
            // 
            // lblSubede
            // 
            lblSubede.AutoSize = true;
            lblSubede.Location = new Point(68, 46);
            lblSubede.Name = "lblSubede";
            lblSubede.Size = new Size(17, 20);
            lblSubede.TabIndex = 12;
            lblSubede.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(51, 15);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 11;
            label3.Text = "Şubede";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(lblYolda);
            panel4.Controls.Add(label4);
            panel4.Location = new Point(234, 249);
            panel4.Name = "panel4";
            panel4.Size = new Size(152, 101);
            panel4.TabIndex = 10;
            // 
            // lblYolda
            // 
            lblYolda.AutoSize = true;
            lblYolda.Location = new Point(68, 43);
            lblYolda.Name = "lblYolda";
            lblYolda.Size = new Size(17, 20);
            lblYolda.TabIndex = 1;
            lblYolda.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(53, 15);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 0;
            label4.Text = "Yolda";
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(lblDagitimda);
            panel5.Controls.Add(label5);
            panel5.Location = new Point(406, 249);
            panel5.Name = "panel5";
            panel5.Size = new Size(152, 101);
            panel5.TabIndex = 10;
            // 
            // lblDagitimda
            // 
            lblDagitimda.AutoSize = true;
            lblDagitimda.Location = new Point(70, 46);
            lblDagitimda.Name = "lblDagitimda";
            lblDagitimda.Size = new Size(17, 20);
            lblDagitimda.TabIndex = 11;
            lblDagitimda.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(36, 15);
            label5.Name = "label5";
            label5.Size = new Size(80, 20);
            label5.TabIndex = 0;
            label5.Text = "Dağıtımda";
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(lblTeslimEdildi);
            panel6.Controls.Add(label6);
            panel6.Location = new Point(585, 249);
            panel6.Name = "panel6";
            panel6.Size = new Size(152, 101);
            panel6.TabIndex = 10;
            // 
            // lblTeslimEdildi
            // 
            lblTeslimEdildi.AutoSize = true;
            lblTeslimEdildi.Location = new Point(67, 46);
            lblTeslimEdildi.Name = "lblTeslimEdildi";
            lblTeslimEdildi.Size = new Size(17, 20);
            lblTeslimEdildi.TabIndex = 1;
            lblTeslimEdildi.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 15);
            label6.Name = "label6";
            label6.Size = new Size(93, 20);
            label6.TabIndex = 0;
            label6.Text = "Teslim Edildi";
            // 
            // chartKargolar
            // 
            chartArea2.Name = "ChartArea1";
            chartKargolar.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartKargolar.Legends.Add(legend2);
            chartKargolar.Location = new Point(59, 356);
            chartKargolar.Name = "chartKargolar";
            series2.ChartArea = "ChartArea1";
            series2.Color = Color.FromArgb(255, 128, 0);
            series2.IsValueShownAsLabel = true;
            series2.IsVisibleInLegend = false;
            series2.Legend = "Legend1";
            series2.Name = "Kargolar";
            chartKargolar.Series.Add(series2);
            chartKargolar.Size = new Size(680, 346);
            chartKargolar.TabIndex = 11;
            chartKargolar.Text = "chart1";
            // 
            // btnYenile
            // 
            btnYenile.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnYenile.Location = new Point(59, 719);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(341, 84);
            btnYenile.TabIndex = 12;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = true;
            btnYenile.Click += btnYenile_Click;
            // 
            // btnRaporKaydet
            // 
            btnRaporKaydet.BackColor = Color.FromArgb(255, 128, 0);
            btnRaporKaydet.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnRaporKaydet.ForeColor = Color.White;
            btnRaporKaydet.Location = new Point(412, 719);
            btnRaporKaydet.Name = "btnRaporKaydet";
            btnRaporKaydet.Size = new Size(327, 84);
            btnRaporKaydet.TabIndex = 13;
            btnRaporKaydet.Text = "Raporu Kaydet";
            btnRaporKaydet.UseVisualStyleBackColor = false;
            btnRaporKaydet.Click += btnRaporKaydet_Click;
            // 
            // FrmRaporlar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 817);
            Controls.Add(btnRaporKaydet);
            Controls.Add(btnYenile);
            Controls.Add(chartKargolar);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnGeri);
            Controls.Add(lblBaslik);
            Controls.Add(pictureBox1);
            Name = "FrmRaporlar";
            Text = "FrmRaporlar";
            Load += FrmRaporlar_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartKargolar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label lblToplamKargo;
        private Panel panel2;
        private Label lblToplamUcret;
        private Label lblUcretBaslik;
        private Panel panel3;
        private Label lblSubede;
        private Label label3;
        private Panel panel4;
        private Label lblYolda;
        private Label label4;
        private Panel panel5;
        private Label lblDagitimda;
        private Label label5;
        private Panel panel6;
        private Label lblTeslimEdildi;
        private Label label6;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartKargolar;
        private Button btnYenile;
        private Button btnRaporKaydet;
        private SaveFileDialog saveFileDialog1;
        private PictureBox pictureBox1;
        private Label lblBaslik;
        private Button btnGeri;
        private Label label1;
    }
}