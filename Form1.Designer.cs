namespace Oto_Teknik_Servis___Yedek_Parça_Yönetimi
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnAraçSil = new System.Windows.Forms.Button();
            this.btnRapor = new System.Windows.Forms.Button();
            this.btnServisKayit = new System.Windows.Forms.Button();
            this.btnStok = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblCiro = new System.Windows.Forms.Label();
            this.lblAktifServis = new System.Windows.Forms.Label();
            this.lblStokUyari = new System.Windows.Forms.Label();
            this.dgvListe = new System.Windows.Forms.DataGridView();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListe)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gray;
            this.panel1.Controls.Add(this.btnAraçSil);
            this.panel1.Controls.Add(this.btnRapor);
            this.panel1.Controls.Add(this.btnServisKayit);
            this.panel1.Controls.Add(this.btnStok);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(228, 654);
            this.panel1.TabIndex = 0;
            // 
            // btnAraçSil
            // 
            this.btnAraçSil.Font = new System.Drawing.Font("Algerian", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAraçSil.Location = new System.Drawing.Point(29, 414);
            this.btnAraçSil.Name = "btnAraçSil";
            this.btnAraçSil.Size = new System.Drawing.Size(142, 73);
            this.btnAraçSil.TabIndex = 4;
            this.btnAraçSil.Text = "ARACI SİL / TESLİM ET";
            this.btnAraçSil.UseVisualStyleBackColor = true;
            this.btnAraçSil.Click += new System.EventHandler(this.btnAraçSil_Click);
            // 
            // btnRapor
            // 
            this.btnRapor.Font = new System.Drawing.Font("Algerian", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRapor.Location = new System.Drawing.Point(29, 299);
            this.btnRapor.Name = "btnRapor";
            this.btnRapor.Size = new System.Drawing.Size(142, 69);
            this.btnRapor.TabIndex = 3;
            this.btnRapor.Text = "Raporlar & Analiz";
            this.btnRapor.UseVisualStyleBackColor = true;
            this.btnRapor.Click += new System.EventHandler(this.btnRaporlar_Click);
            // 
            // btnServisKayit
            // 
            this.btnServisKayit.Font = new System.Drawing.Font("Algerian", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnServisKayit.Location = new System.Drawing.Point(29, 83);
            this.btnServisKayit.Name = "btnServisKayit";
            this.btnServisKayit.Size = new System.Drawing.Size(142, 61);
            this.btnServisKayit.TabIndex = 1;
            this.btnServisKayit.Text = "SERVİS KAYITLARI";
            this.btnServisKayit.UseVisualStyleBackColor = true;
            this.btnServisKayit.Click += new System.EventHandler(this.btnYeniKayit_Click);
            // 
            // btnStok
            // 
            this.btnStok.Font = new System.Drawing.Font("Algerian", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStok.Location = new System.Drawing.Point(29, 182);
            this.btnStok.Name = "btnStok";
            this.btnStok.Size = new System.Drawing.Size(142, 77);
            this.btnStok.TabIndex = 2;
            this.btnStok.Text = "Yedek Parça / Stok";
            this.btnStok.UseVisualStyleBackColor = true;
            this.btnStok.Click += new System.EventHandler(this.btnStokGit_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Silver;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.txtArama);
            this.panel2.Controls.Add(this.lblCiro);
            this.panel2.Controls.Add(this.lblAktifServis);
            this.panel2.Controls.Add(this.lblStokUyari);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(228, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(924, 109);
            this.panel2.TabIndex = 1;
            // 
            // lblCiro
            // 
            this.lblCiro.AutoSize = true;
            this.lblCiro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblCiro.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCiro.Location = new System.Drawing.Point(563, 68);
            this.lblCiro.Name = "lblCiro";
            this.lblCiro.Size = new System.Drawing.Size(183, 25);
            this.lblCiro.TabIndex = 4;
            this.lblCiro.Text = "Günlük Ciro: 0 TL";
            // 
            // lblAktifServis
            // 
            this.lblAktifServis.AutoSize = true;
            this.lblAktifServis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblAktifServis.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAktifServis.Location = new System.Drawing.Point(3, 68);
            this.lblAktifServis.Name = "lblAktifServis";
            this.lblAktifServis.Size = new System.Drawing.Size(208, 25);
            this.lblAktifServis.TabIndex = 2;
            this.lblAktifServis.Text = "Aktif Servis Kaydı: 0";
            // 
            // lblStokUyari
            // 
            this.lblStokUyari.AutoSize = true;
            this.lblStokUyari.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblStokUyari.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStokUyari.Location = new System.Drawing.Point(243, 68);
            this.lblStokUyari.Name = "lblStokUyari";
            this.lblStokUyari.Size = new System.Drawing.Size(233, 25);
            this.lblStokUyari.TabIndex = 3;
            this.lblStokUyari.Text = "Kritik Stok Uyarısı: Yok";
            // 
            // dgvListe
            // 
            this.dgvListe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvListe.Location = new System.Drawing.Point(228, 109);
            this.dgvListe.Name = "dgvListe";
            this.dgvListe.ReadOnly = true;
            this.dgvListe.RowHeadersWidth = 51;
            this.dgvListe.RowTemplate.Height = 24;
            this.dgvListe.Size = new System.Drawing.Size(924, 545);
            this.dgvListe.TabIndex = 2;
            // 
            // txtArama
            // 
            this.txtArama.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtArama.Location = new System.Drawing.Point(661, 12);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(169, 29);
            this.txtArama.TabIndex = 5;
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(472, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 25);
            this.label1.TabIndex = 6;
            this.label1.Text = "PLAKA ARA :";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1152, 654);
            this.Controls.Add(this.dgvListe);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Oto Teknik Servis & Yedek Parça Yönetim Paneli";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Click += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListe)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnServisKayit;
        private System.Windows.Forms.Button btnStok;
        private System.Windows.Forms.Button btnRapor;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblCiro;
        private System.Windows.Forms.Label lblAktifServis;
        private System.Windows.Forms.Label lblStokUyari;
        private System.Windows.Forms.DataGridView dgvListe;
        private System.Windows.Forms.Button btnAraçSil;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtArama;
    }
}

