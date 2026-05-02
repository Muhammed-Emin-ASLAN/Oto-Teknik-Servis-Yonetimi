using System;

namespace Oto_Teknik_Servis___Yedek_Parça_Yönetimi.Models
{
    public class Parca
    {
        public string ParcaID { get; set; }     // Parçanın kodu veya barkodu
        public string Ad { get; set; }          // Parçanın adı (Örn: Fren Balatası)
        public int StokAdedi { get; set; }      // Elimizde kaç tane var?
        public decimal BirimFiyat { get; set; } // Bir tanesinin satış fiyatı
    }
}