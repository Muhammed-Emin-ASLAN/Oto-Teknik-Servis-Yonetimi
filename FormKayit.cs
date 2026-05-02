using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Oto_Teknik_Servis___Yedek_Parça_Yönetimi.Models;
using Oto_Teknik_Servis___Yedek_Parça_Yönetimi.Data;

namespace Oto_Teknik_Servis___Yedek_Parça_Yönetimi
{
    public partial class FormKayit : Form
    {
        // Araca takılan parçaları geçici olarak burada tutuyoruz
        List<Parca> takilanParcalar = new List<Parca>();

        public FormKayit()
        {
            InitializeComponent();
        }

        private void FormKayit_Load(object sender, EventArgs e)
        {
            StoklariDoldur();
            DurumlariDoldur();
            MaliyetHesapla();
        }

        // ComboBox'ın boş gelme sorununu çözen metod
        private void StoklariDoldur()
        {
            var stokListesi = VeriYonetici.StokOku();

            cmbStoktanSec.DataSource = null; // Bağlantıyı sıfırla
            if (stokListesi != null && stokListesi.Count > 0)
            {
                cmbStoktanSec.DataSource = stokListesi;
                cmbStoktanSec.DisplayMember = "Ad"; // Parca.cs içindeki 'Ad' özelliği
                cmbStoktanSec.ValueMember = "ParcaID";
            }
            else
            {
                // Eğer burası çalışıyorsa JSON dosyan boştur veya okunmuyordur
                lblToplamMaliyet.Text = "STOKTA PARÇA YOK!";
            }
        }

        private void DurumlariDoldur()
        {
            cmbDurum.Items.Clear();
            cmbDurum.Items.AddRange(new string[] { "Bekliyor", "İşlemde", "Tamamlandı" });
            if (cmbDurum.Items.Count > 0) cmbDurum.SelectedIndex = 0;
        }

        // SAĞDAKİ KÜÇÜK "EKLE" BUTONU (Parçayı araca ekler)
        private void btnParcaEkleListeye_Click(object sender, EventArgs e)
        {
            if (cmbStoktanSec.SelectedItem is Parca secilen)
            {
                // 1. Listeye ekle
                takilanParcalar.Add(secilen);

                // 2. Ekranda ListBox'a yaz
                lstEklenenParcalar.Items.Add($"{secilen.Ad} - {secilen.BirimFiyat} TL");

                // 3. Toplam maliyeti güncelle
                MaliyetHesapla();
            }
            else
            {
                MessageBox.Show("Lütfen önce stoktan bir parça seçin!");
            }
        }

        // İŞÇİLİK DEĞİŞTİKÇE HESAPLA
        private void nmIscilik_ValueChanged(object sender, EventArgs e)
        {
            MaliyetHesapla();
        }

        private void MaliyetHesapla()
        {
            decimal iscilik = nmIscilik.Value;
            decimal parcaToplami = takilanParcalar.Sum(p => p.BirimFiyat);
            decimal toplam = iscilik + parcaToplami;

            lblToplamMaliyet.Text = $"TOPLAM MALİYET: {toplam} TL";
        }

        // ANA "KAYDET" BUTONU (Alttaki Büyük Buton)
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaka.Text))
            {
                MessageBox.Show("Plaka girmek zorunludur!");
                return;
            }

            var tumKayitlar = VeriYonetici.ServisleriOku();

            ServisKayit yeni = new ServisKayit()
            {
                Plaka = txtPlaka.Text.ToUpper(),
                MarkaModel = txtMarkaModel.Text,
                MusteriSikayeti = txtSikayet.Text,
                IscilikUcreti = nmIscilik.Value,
                Durum = cmbDurum.SelectedItem?.ToString() ?? "Bekliyor",
                GirisTarihi = DateTime.Now,
                KullanilanParcalar = takilanParcalar
            };

            tumKayitlar.Add(yeni);
            VeriYonetici.ServisleriKaydet(tumKayitlar);

            MessageBox.Show($"{yeni.Plaka} aracı başarıyla kaydedildi.");
            this.Close();
        }

        private void txtPlaka_TextChanged(object sender, EventArgs e)
        {
         
            // Küçük harfi büyüğe çevir
            string metin = txtPlaka.Text.ToUpper().Replace(" ", ""); // Önce boşlukları temizle

            // Plaka formatı kontrolü (Örn: 38 AA 123 veya 38 A 1234)
            if (metin.Length > 2)
            {
                // İlk iki rakamdan sonra boşluk ekle (Şehir kodu)
                metin = metin.Insert(2, " ");
            }

            // Harf grubundan sonraki boşluk için (Basit bir mantık)
            // Bu kısım plakadaki harf sayısına göre (1, 2 veya 3 harf) değişebilir.
            // Şimdilik sadece büyük harf yapmak bile kullanıcıyı çok rahatlatır.

            txtPlaka.Text = metin;
            txtPlaka.SelectionStart = txtPlaka.Text.Length;
        }
    }
}