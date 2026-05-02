using Oto_Teknik_Servis___Yedek_Parça_Yönetimi.Data;
using Oto_Teknik_Servis___Yedek_Parça_Yönetimi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Oto_Teknik_Servis___Yedek_Parça_Yönetimi
{
    public partial class FormStok : Form
    {
        List<Parca> stokListesi = new List<Parca>();

        public FormStok()
        {
            InitializeComponent();
        }

        // Form açıldığında verileri yükler
        private void FormStok_Load(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        // Veriyi hem JSON'dan okuyan hem de DataGridView'i tazeleyen ana metod
        private void ListeyiYenile()
        {
            stokListesi = VeriYonetici.StokOku();
            dgvStokListesi.DataSource = null;
            if (stokListesi != null)
            {
                dgvStokListesi.DataSource = stokListesi;
            }
        }

        // EKLE BUTONU
        private void btnEkle_Click(object sender, EventArgs e)
        {
            var mevcutStok = VeriYonetici.StokOku();

            // 1. Aynı isimde parça var mı kontrol et
            var varOlan = mevcutStok.FirstOrDefault(p => p.Ad.ToUpper() == txtParcaAd.Text.ToUpper());

            if (varOlan != null)
            {
                // 2. Varsa sadece adedini artır
                varOlan.StokAdedi += (int)nmStokAdet.Value;
                MessageBox.Show("Bu parça zaten vardı, stok adedi güncellendi.");
            }
            else
            {
                // 3. Yoksa yeni parça olarak ekle (Eski kodun)
                Parca yeni = new Parca
                {
                    ParcaID = Guid.NewGuid().ToString().Substring(0, 8),
                    Ad = txtParcaAd.Text.ToUpper(),
                    StokAdedi = (int)nmStokAdet.Value,
                    BirimFiyat = nmBirimFiyat.Value
                };
                mevcutStok.Add(yeni);
            }

            VeriYonetici.StokKaydet(mevcutStok);
            ListeyiYenile(); // Tabloyu yenile
        }

        // SİL BUTONU
        private void btnSil_Click(object sender, EventArgs e)
        {
            // Satır seçili mi ve seçili satırda veri var mı kontrolü
            if (dgvStokListesi.CurrentRow != null && dgvStokListesi.CurrentRow.DataBoundItem != null)
            {
                DialogResult onay = MessageBox.Show("Bu parçayı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes)
                {
                    // Seçili nesneyi Parca tipine dönüştürerek al
                    Parca seciliParca = (Parca)dgvStokListesi.CurrentRow.DataBoundItem;

                    // Listeden kaldır
                    stokListesi.Remove(seciliParca);

                    // JSON dosyasına son hali kaydet
                    VeriYonetici.StokKaydet(stokListesi);

                    MessageBox.Show("Parça silindi.");
                    ListeyiYenile(); // Listeyi tazele
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz parçayı listeden seçin!");
            }
        }

        private void nmStokAdet_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
