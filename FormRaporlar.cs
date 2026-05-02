using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Oto_Teknik_Servis___Yedek_Parça_Yönetimi.Models;
using Oto_Teknik_Servis___Yedek_Parça_Yönetimi.Data;

namespace Oto_Teknik_Servis___Yedek_Parça_Yönetimi
{
    public partial class FormRaporlar : Form
    {
        public FormRaporlar()
        {
            InitializeComponent();
        }

        private void FormRaporlar_Load(object sender, EventArgs e)
        {
            AnalizYap();
        }

        private void AnalizYap()
        {
            // 1. Verileri Oku
            var tumServisler = VeriYonetici.ServisleriOku();

            if (tumServisler == null || tumServisler.Count == 0)
            {
                MessageBox.Show("Analiz edilecek veri bulunamadı! Lütfen önce araç kaydı yapın.", "Bilgi");
                return;
            }

            try
            {
                // 2. Toplam Kazanç Hesabı (İşçilik + Parçalar)
                decimal toplamKazanc = tumServisler.Sum(s =>
                    s.IscilikUcreti + (s.KullanilanParcalar?.Sum(p => p.BirimFiyat) ?? 0));

                lblToplamKazanc.Text = $"Toplam Brüt Kazanç: {toplamKazanc:N2} TL";

                // 3. En Çok Gelen Araç Markası
                var enCokMarka = tumServisler
                    .GroupBy(s => s.MarkaModel)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault()?.Key;

                lblEnCokMarka.Text = $"En Çok Gelen Marka: {enCokMarka ?? "Belirsiz"}";

                // 4. En Çok Kullanılan Parça (SelectMany ile iç içe listeleri tek listeye indiriyoruz)
                var enCokParca = tumServisler
                    .Where(s => s.KullanilanParcalar != null)
                    .SelectMany(s => s.KullanilanParcalar)
                    .GroupBy(p => p.Ad)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault()?.Key;

                lblEnCokParca.Text = $"En Çok Takılan Parça: {enCokParca ?? "Veri Yok"}";

                // 5. Tüm Geçmişi Tabloya Bas (En yeni en üstte)
                dgvTumGecmis.DataSource = null;
                dgvTumGecmis.DataSource = tumServisler.OrderByDescending(x => x.GirisTarihi).ToList();

                // Tabloyu biraz güzelleştirelim
                if (dgvTumGecmis.Columns["KullanilanParcalar"] != null)
                    dgvTumGecmis.Columns["KullanilanParcalar"].Visible = false; // Liste tipindeki veriyi gizle
            }
            catch (Exception ex)
            {
                MessageBox.Show("Analiz sırasında bir hata oluştu: " + ex.Message);
            }
        }

        private void btnDosyaKaydet_Click(object sender, EventArgs e)
        {
            // 1. Verileri oku
            var tumServisler = VeriYonetici.ServisleriOku();

            if (tumServisler == null || tumServisler.Count == 0)
            {
                MessageBox.Show("Kaydedilecek veri bulunamadı.");
                return;
            }

            // 2. Dosya kaydetme penceresini hazırla
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Metin Belgesi|*.txt";
            sfd.FileName = "Servis_Raporu_" + DateTime.Now.ToString("dd_MM_yyyy");

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    List<string> raporSatirlari = new List<string>();
                    raporSatirlari.Add("========= BİRLİK OTO SERVİS RAPORU =========");
                    raporSatirlari.Add($"Rapor Tarihi: {DateTime.Now}");
                    raporSatirlari.Add("-------------------------------------------");

                    foreach (var s in tumServisler)
                    {
                        raporSatirlari.Add($"Plaka: {s.Plaka}");
                        raporSatirlari.Add($"Araç: {s.MarkaModel}");
                        raporSatirlari.Add($"Durum: {s.Durum}");
                        raporSatirlari.Add($"İşçilik: {s.IscilikUcreti} TL");
                        raporSatirlari.Add("-------------------------------------------");
                    }

                    // 3. Dosyayı diske yaz
                    System.IO.File.WriteAllLines(sfd.FileName, raporSatirlari, System.Text.Encoding.UTF8);
                    MessageBox.Show("Rapor başarıyla masaüstüne kaydedildi!", "Sistem Notu");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }
    }
}