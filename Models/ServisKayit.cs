using System;
using System.Collections.Generic;

namespace Oto_Teknik_Servis___Yedek_Parça_Yönetimi.Models
{
    public class ServisKayit
    {
        public string Plaka { get; set; }
        public string MarkaModel { get; set; }
        public string MusteriSikayeti { get; set; }
        public decimal IscilikUcreti { get; set; }
        public string Durum { get; set; }
        public DateTime GirisTarihi { get; set; }
        // Yeni eklenen alan:
        public DateTime? CikisTarihi { get; set; }
        public List<Parca> KullanilanParcalar { get; set; }
    }
}