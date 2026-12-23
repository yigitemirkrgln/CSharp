namespace BiletSatis
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbBiletAdedi = new System.Windows.Forms.ComboBox();
            this.cmbFilmAdi = new System.Windows.Forms.ComboBox();
            this.btnSatisEkle = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbBiletTuru = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lbKayit = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // cmbBiletAdedi
            // 
            this.cmbBiletAdedi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbBiletAdedi.FormattingEnabled = true;
            this.cmbBiletAdedi.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.cmbBiletAdedi.Location = new System.Drawing.Point(404, 193);
            this.cmbBiletAdedi.Name = "cmbBiletAdedi";
            this.cmbBiletAdedi.Size = new System.Drawing.Size(206, 32);
            this.cmbBiletAdedi.TabIndex = 0;
            // 
            // cmbFilmAdi
            // 
            this.cmbFilmAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbFilmAdi.FormattingEnabled = true;
            this.cmbFilmAdi.Items.AddRange(new object[] {
            "Fast and Furious 11",
            "HTTYD 4",
            "Shrek 6",
            "Toy Story 7",
            "Tomb Raider",
            "Ayla 2"});
            this.cmbFilmAdi.Location = new System.Drawing.Point(404, 127);
            this.cmbFilmAdi.Name = "cmbFilmAdi";
            this.cmbFilmAdi.Size = new System.Drawing.Size(206, 32);
            this.cmbFilmAdi.TabIndex = 1;
            // 
            // btnSatisEkle
            // 
            this.btnSatisEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSatisEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSatisEkle.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnSatisEkle.Location = new System.Drawing.Point(404, 351);
            this.btnSatisEkle.Name = "btnSatisEkle";
            this.btnSatisEkle.Size = new System.Drawing.Size(210, 44);
            this.btnSatisEkle.TabIndex = 3;
            this.btnSatisEkle.Text = "Satış Yap";
            this.btnSatisEkle.UseVisualStyleBackColor = false;
            this.btnSatisEkle.Click += new System.EventHandler(this.btnSatisEkle_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(220, 193);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 24);
            this.label1.TabIndex = 4;
            this.label1.Text = "Bilet Adedini Seçin :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(289, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 24);
            this.label2.TabIndex = 5;
            this.label2.Text = "Film Seçin :";
            // 
            // cmbBiletTuru
            // 
            this.cmbBiletTuru.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbBiletTuru.FormattingEnabled = true;
            this.cmbBiletTuru.Items.AddRange(new object[] {
            "Standart Bilet",
            "Öğrenci Bileti (%25 İndirim)",
            "VIP Bilet (Ek Ücret)"});
            this.cmbBiletTuru.Location = new System.Drawing.Point(404, 257);
            this.cmbBiletTuru.Name = "cmbBiletTuru";
            this.cmbBiletTuru.Size = new System.Drawing.Size(206, 32);
            this.cmbBiletTuru.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(220, 260);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(175, 24);
            this.label3.TabIndex = 4;
            this.label3.Text = "Bilet Türünü Seçin :";
            // 
            // lbKayit
            // 
            this.lbKayit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbKayit.FormattingEnabled = true;
            this.lbKayit.ItemHeight = 24;
            this.lbKayit.Location = new System.Drawing.Point(655, 123);
            this.lbKayit.Name = "lbKayit";
            this.lbKayit.Size = new System.Drawing.Size(529, 412);
            this.lbKayit.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.Color.DarkGray;
            this.label4.Location = new System.Drawing.Point(210, 486);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(433, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Not : VIP Bilet\'e ek olarak 150 TL ek ücret uygulanır. (Loca/İkram Parası) ";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.ForestGreen;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1256, 76);
            this.panel1.TabIndex = 8;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.ForestGreen;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 76);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(87, 496);
            this.panel2.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1256, 572);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbKayit);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSatisEkle);
            this.Controls.Add(this.cmbFilmAdi);
            this.Controls.Add(this.cmbBiletTuru);
            this.Controls.Add(this.cmbBiletAdedi);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Paşa Sinema Bilet Satışı";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbBiletAdedi;
        private System.Windows.Forms.ComboBox cmbFilmAdi;
        private System.Windows.Forms.Button btnSatisEkle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbBiletTuru;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox lbKayit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
    }
}

