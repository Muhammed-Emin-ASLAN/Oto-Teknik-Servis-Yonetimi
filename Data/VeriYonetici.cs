using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Oto_Teknik_Servis___Yedek_Parça_Yönetimi.Models;

namespace Oto_Teknik_Servis___Yedek_Parça_Yönetimi.Data
{
    public static class VeriYonetici
    {
        // Verilerin kaydedileceği dosyaların isimleri
        private static string servisDosyasi = "servisler.json";
        private static string stokDosyasi = "stoklar.json";

        // Servis Kayıtlarını Kaydet
        public static void ServisleriKaydet(List<ServisKayit> kayitlar)
        {
            string json = JsonConvert.SerializeObject(kayitlar, Formatting.Indented);
            File.WriteAllText(servisDosyasi, json);
        }

        // Servis Kayıtlarını Oku
        public static List<ServisKayit> ServisleriOku()
        {
            if (!File.Exists(servisDosyasi)) return new List<ServisKayit>();
            string json = File.ReadAllText(servisDosyasi);
            return JsonConvert.DeserializeObject<List<ServisKayit>>(json);
        }

        // Stok (Parça) Listesini Kaydet
        public static void StokKaydet(List<Parca> parcalar)
        {
            string json = JsonConvert.SerializeObject(parcalar, Formatting.Indented);
            File.WriteAllText(stokDosyasi, json);
        }

        // Stok (Parça) Listesini Oku
        public static List<Parca> StokOku()
        {
            if (!File.Exists(stokDosyasi)) return new List<Parca>();
            string json = File.ReadAllText(stokDosyasi);
            return JsonConvert.DeserializeObject<List<Parca>>(json);
        }
    }
}
