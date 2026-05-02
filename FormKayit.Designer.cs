namespace Oto_Teknik_Servis___Yedek_Parça_Yönetimi
{
    partial class FormKayit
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPlaka = new System.Windows.Forms.TextBox();
            this.txtMarkaModel = new System.Windows.Forms.TextBox();
            this.txtSikayet = new System.Windows.Forms.TextBox();
            this.nmIscilik = new System.Windows.Forms.NumericUpDown();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbStoktanSec = new System.Windows.Forms.ComboBox();
            this.btnParcaEkleListeye = new System.Windows.Forms.Button();
            this.lstEklenenParcalar = new System.Windows.Forms.ListBox();
            this.lblToplamMaliyet = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nmIscilik)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(196, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "PLAKA :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(90, 131);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(213, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "MARKA/MODEL :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(39, 187);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(264, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "MÜŞTERİ ŞİKAYETİ :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(87, 237);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(216, 29);
            this.label4.TabIndex = 3;
            this.label4.Text = "İŞÇİLİK ÜCRETİ :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(183, 297);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(120, 29);
            this.label5.TabIndex = 4;
            this.label5.Text = "DURUM :";
            // 
            // txtPlaka
            // 
            this.txtPlaka.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPlaka.Location = new System.Drawing.Point(339, 82);
            this.txtPlaka.Name = "txtPlaka";
            this.txtPlaka.Size = new System.Drawing.Size(243, 28);
            this.txtPlaka.TabIndex = 5;
            this.txtPlaka.TextChanged += new System.EventHandler(this.txtPlaka_TextChanged);
            // 
            // txtMarkaModel
            // 
            this.txtMarkaModel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMarkaModel.Location = new System.Drawing.Point(339, 131);
            this.txtMarkaModel.Name = "txtMarkaModel";
            this.txtMarkaModel.Size = new System.Drawing.Size(243, 28);
            this.txtMarkaModel.TabIndex = 6;
            // 
            // txtSikayet
            // 
            this.txtSikayet.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSikayet.Location = new System.Drawing.Point(339, 185);
            this.txtSikayet.Name = "txtSikayet";
            this.txtSikayet.Size = new System.Drawing.Size(243, 28);
            this.txtSikayet.TabIndex = 7;
            // 
            // nmIscilik
            // 
            this.nmIscilik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nmIscilik.Location = new System.Drawing.Point(339, 234);
            this.nmIscilik.Maximum = new decimal(new int[] {
            -1246935018,
            2105,
            0,
            0});
            this.nmIscilik.Name = "nmIscilik";
            this.nmIscilik.Size = new System.Drawing.Size(243, 30);
            this.nmIscilik.TabIndex = 8;
            // 
            // cmbDurum
            // 
            this.cmbDurum.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbDurum.FormattingEnabled = true;
            this.cmbDurum.Location = new System.Drawing.Point(338, 291);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(244, 33);
            this.cmbDurum.TabIndex = 9;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.White;
            this.btnKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.Location = new System.Drawing.Point(188, 526);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(145, 49);
            this.btnKaydet.TabIndex = 10;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(694, 44);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(292, 29);
            this.label6.TabIndex = 11;
            this.label6.Text = "PARÇA SEÇME PANELİ";
            // 
            // cmbStoktanSec
            // 
            this.cmbStoktanSec.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbStoktanSec.FormattingEnabled = true;
            this.cmbStoktanSec.Location = new System.Drawing.Point(721, 90);
            this.cmbStoktanSec.Name = "cmbStoktanSec";
            this.cmbStoktanSec.Size = new System.Drawing.Size(244, 33);
            this.cmbStoktanSec.TabIndex = 12;
            // 
            // btnParcaEkleListeye
            // 
            this.btnParcaEkleListeye.BackColor = System.Drawing.Color.White;
            this.btnParcaEkleListeye.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnParcaEkleListeye.Location = new System.Drawing.Point(398, 526);
            this.btnParcaEkleListeye.Name = "btnParcaEkleListeye";
            this.btnParcaEkleListeye.Size = new System.Drawing.Size(145, 49);
            this.btnParcaEkleListeye.TabIndex = 13;
            this.btnParcaEkleListeye.Text = "EKLE";
            this.btnParcaEkleListeye.UseVisualStyleBackColor = false;
            this.btnParcaEkleListeye.Click += new System.EventHandler(this.btnParcaEkleListeye_Click);
            // 
            // lstEklenenParcalar
            // 
            this.lstEklenenParcalar.FormattingEnabled = true;
            this.lstEklenenParcalar.ItemHeight = 16;
            this.lstEklenenParcalar.Location = new System.Drawing.Point(721, 171);
            this.lstEklenenParcalar.Name = "lstEklenenParcalar";
            this.lstEklenenParcalar.Size = new System.Drawing.Size(244, 260);
            this.lstEklenenParcalar.TabIndex = 14;
            // 
            // lblToplamMaliyet
            // 
            this.lblToplamMaliyet.AutoSize = true;
            this.lblToplamMaliyet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamMaliyet.Location = new System.Drawing.Point(716, 452);
            this.lblToplamMaliyet.Name = "lblToplamMaliyet";
            this.lblToplamMaliyet.Size = new System.Drawing.Size(207, 25);
            this.lblToplamMaliyet.TabIndex = 15;
            this.lblToplamMaliyet.Text = "TOPLAM  MALİYET";
            // 
            // FormKayit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(1148, 627);
            this.Controls.Add(this.lblToplamMaliyet);
            this.Controls.Add(this.lstEklenenParcalar);
            this.Controls.Add(this.btnParcaEkleListeye);
            this.Controls.Add(this.cmbStoktanSec);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.cmbDurum);
            this.Controls.Add(this.nmIscilik);
            this.Controls.Add(this.txtSikayet);
            this.Controls.Add(this.txtMarkaModel);
            this.Controls.Add(this.txtPlaka);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormKayit";
            this.Text = "FormKayit";
            this.Load += new System.EventHandler(this.FormKayit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nmIscilik)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPlaka;
        private System.Windows.Forms.TextBox txtMarkaModel;
        private System.Windows.Forms.TextBox txtSikayet;
        private System.Windows.Forms.NumericUpDown nmIscilik;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbStoktanSec;
        private System.Windows.Forms.Button btnParcaEkleListeye;
        private System.Windows.Forms.ListBox lstEklenenParcalar;
        private System.Windows.Forms.Label lblToplamMaliyet;
    }
}