using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Oto_Teknik_Servis___Yedek_Parça_Yönetimi.Models;
using Oto_Teknik_Servis___Yedek_Parça_Yönetimi.Data;

namespace Oto_Teknik_Servis___Yedek_Parça_Yönetimi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Yenile();
        }

        public void Yenile()
        {
            ListeyiYukle();
            CiroHesapla();
            StokKontrolEt();
        }

        private void ListeyiYukle()
        {
            var servisler = VeriYonetici.ServisleriOku();
            dgvListe.DataSource = null;
            if (servisler != null)
            {
                // Sadece dükkanda olan araçları göster
                dgvListe.DataSource = servisler.Where(x => x.Durum != "Teslim Edildi").ToList();
            }
        }

        private void CiroHesapla()
        {
            var servisler = VeriYonetici.ServisleriOku();
            decimal gunlukToplam = 0;

            if (servisler != null)
            {
                // Sadece BUGÜN girilen veya bugün teslim edilen araçları filtreliyoruz
                // DateTime.Today, saati 00:00:00 olarak alır, böylece sadece tarihe bakarız.
                var bugunkuIsler = servisler.Where(s => s.GirisTarihi.Date == DateTime.Today).ToList();

                foreach (var servis in bugunkuIsler)
                {
                    decimal parcaToplami = servis.KullanilanParcalar?.Sum(p => p.BirimFiyat) ?? 0;
                    gunlukToplam += (servis.IscilikUcreti + parcaToplami);
                }
            }

            // Etiketi "Günlük Ciro" olarak güncelliyoruz
            lblCiro.Text = $"Bugünkü Ciro: {gunlukToplam:N2} TL";
            lblAktifServis.Text = $"Aktif Servis Kaydı: {dgvListe.Rows.Count}";
        }

        private void StokKontrolEt()
        {
            // VeriYonetici içindeki doğru metod ismi olan StokOku kullanıldı
            var tumParcalar = VeriYonetici.StokOku();
            if (tumParcalar == null) return;

            var kritikParcalar = tumParcalar.Where(p => p.StokAdedi < 5).Select(p => p.Ad).ToList();

            if (kritikParcalar.Count > 0)
            {
                lblStokUyari.Text = "Kritik Stok: " + string.Join(", ", kritikParcalar);
                lblStokUyari.ForeColor = Color.Red;
            }
            else
            {
                lblStokUyari.Text = "Kritik Stok Uyarısı: Yok";
                lblStokUyari.ForeColor = Color.Black;
            }
        }

        private void btnAraçSil_Click(object sender, EventArgs e)
        {
            if (dgvListe.CurrentRow != null)
            {
                ServisKayit seciliKayit = (ServisKayit)dgvListe.CurrentRow.DataBoundItem;

                if (seciliKayit.Durum == "Teslim Edildi")
                {
                    MessageBox.Show("Bu araç zaten teslim edilmiş!", "Uyarı");
                    return;
                }

                DialogResult onay = MessageBox.Show($"{seciliKayit.Plaka} aracını teslim etmek istiyor musunuz?", "Teslimat", MessageBoxButtons.YesNo);

                if (onay == DialogResult.Yes)
                {
                    var tumKayitlar = VeriYonetici.ServisleriOku();
                    var islenecek = tumKayitlar.FirstOrDefault(x => x.Plaka == seciliKayit.Plaka && x.GirisTarihi == seciliKayit.GirisTarihi);

                    if (islenecek != null)
                    {
                        // 1. Durumu Güncelle
                        islenecek.Durum = "Teslim Edildi";
                        islenecek.CikisTarihi = DateTime.Now;

                        // 2. STOKTAN DÜŞME İŞLEMİ
                        if (islenecek.KullanilanParcalar != null)
                        {
                            var mevcutStok = VeriYonetici.StokOku();
                            foreach (var p in islenecek.KullanilanParcalar)
                            {
                                var stoktaki = mevcutStok.FirstOrDefault(x => x.Ad == p.Ad);
                                if (stoktaki != null && stoktaki.StokAdedi > 0)
                                {
                                    stoktaki.StokAdedi--; // Stoğu bir azalt
                                }
                            }
                            VeriYonetici.StokKaydet(mevcutStok); // Güncel stoğu kaydet
                        }

                        VeriYonetici.ServisleriKaydet(tumKayitlar);
                        MessageBox.Show("Araç teslim edildi ve stoklar güncellendi.");
                        Yenile();
                    }
                }
            }
        }

        private void btnYeniKayit_Click(object sender, EventArgs e) { FormKayit frm = new FormKayit(); frm.ShowDialog(); Yenile(); }
        private void btnStokGit_Click(object sender, EventArgs e) { FormStok frm = new FormStok(); frm.ShowDialog(); Yenile(); }
        private void btnRaporlar_Click(object sender, EventArgs e) { FormRaporlar frm = new FormRaporlar(); frm.ShowDialog(); Yenile(); }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            string aranan = txtArama.Text.ToUpper().Trim();
            var tumServisler = VeriYonetici.ServisleriOku();

            if (string.IsNullOrEmpty(aranan))
            {
                // Eğer arama kutusu boşsa tüm listeyi göster
                dgvListe.DataSource = null;
                dgvListe.DataSource = tumServisler;
            }
            else
            {
                // Plaka içinde aranan harfler geçenleri filtrele
                var filtrelenmişListe = tumServisler
                    .Where(s => s.Plaka.Contains(aranan))
                    .ToList();

                dgvListe.DataSource = null;
                dgvListe.DataSource = filtrelenmişListe;
            }

            // Sütun başlıklarını tekrar düzeltmek gerekebilir
            //GridDuzenle();
        }
    }
}