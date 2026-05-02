namespace Oto_Teknik_Servis___Yedek_Parça_Yönetimi
{
    partial class FormRaporlar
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnDosyaKaydet = new System.Windows.Forms.Button();
            this.lblEnCokParca = new System.Windows.Forms.Label();
            this.lblEnCokMarka = new System.Windows.Forms.Label();
            this.lblToplamKazanc = new System.Windows.Forms.Label();
            this.dgvTumGecmis = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumGecmis)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.groupBox1.Controls.Add(this.btnDosyaKaydet);
            this.groupBox1.Controls.Add(this.lblEnCokParca);
            this.groupBox1.Controls.Add(this.lblEnCokMarka);
            this.groupBox1.Controls.Add(this.lblToplamKazanc);
            this.groupBox1.Font = new System.Drawing.Font("Modern No. 20", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(39, 41);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1017, 229);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "GENEL İSTATİSTİKLER";
            // 
            // btnDosyaKaydet
            // 
            this.btnDosyaKaydet.Font = new System.Drawing.Font("Algerian", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDosyaKaydet.Location = new System.Drawing.Point(482, 141);
            this.btnDosyaKaydet.Name = "btnDosyaKaydet";
            this.btnDosyaKaydet.Size = new System.Drawing.Size(132, 61);
            this.btnDosyaKaydet.TabIndex = 5;
            this.btnDosyaKaydet.Text = "Raporu Kaydet";
            this.btnDosyaKaydet.UseVisualStyleBackColor = true;
            this.btnDosyaKaydet.Click += new System.EventHandler(this.btnDosyaKaydet_Click);
            // 
            // lblEnCokParca
            // 
            this.lblEnCokParca.AutoSize = true;
            this.lblEnCokParca.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblEnCokParca.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEnCokParca.Location = new System.Drawing.Point(453, 65);
            this.lblEnCokParca.Name = "lblEnCokParca";
            this.lblEnCokParca.Size = new System.Drawing.Size(300, 25);
            this.lblEnCokParca.TabIndex = 3;
            this.lblEnCokParca.Text = "EN ÇOK TAKILAN PARÇA : -";
            // 
            // lblEnCokMarka
            // 
            this.lblEnCokMarka.AutoSize = true;
            this.lblEnCokMarka.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblEnCokMarka.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEnCokMarka.Location = new System.Drawing.Point(10, 158);
            this.lblEnCokMarka.Name = "lblEnCokMarka";
            this.lblEnCokMarka.Size = new System.Drawing.Size(282, 25);
            this.lblEnCokMarka.TabIndex = 4;
            this.lblEnCokMarka.Text = "EN ÇOK GELEN MARKA : -";
            // 
            // lblToplamKazanc
            // 
            this.lblToplamKazanc.AutoSize = true;
            this.lblToplamKazanc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblToplamKazanc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamKazanc.Location = new System.Drawing.Point(10, 65);
            this.lblToplamKazanc.Name = "lblToplamKazanc";
            this.lblToplamKazanc.Size = new System.Drawing.Size(254, 25);
            this.lblToplamKazanc.TabIndex = 3;
            this.lblToplamKazanc.Text = "TOPLAM KAZANÇ :0 TL";
            // 
            // dgvTumGecmis
            // 
            this.dgvTumGecmis.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvTumGecmis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTumGecmis.Location = new System.Drawing.Point(39, 303);
            this.dgvTumGecmis.Name = "dgvTumGecmis";
            this.dgvTumGecmis.RowHeadersWidth = 51;
            this.dgvTumGecmis.RowTemplate.Height = 24;
            this.dgvTumGecmis.Size = new System.Drawing.Size(1017, 293);
            this.dgvTumGecmis.TabIndex = 1;
            // 
            // FormRaporlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(1140, 633);
            this.Controls.Add(this.dgvTumGecmis);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormRaporlar";
            this.Text = "FormRaporlar";
            this.Load += new System.EventHandler(this.FormRaporlar_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumGecmis)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblEnCokParca;
        private System.Windows.Forms.Label lblEnCokMarka;
        private System.Windows.Forms.Label lblToplamKazanc;
        private System.Windows.Forms.DataGridView dgvTumGecmis;
        private System.Windows.Forms.Button btnDosyaKaydet;
    }
}