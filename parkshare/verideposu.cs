using System;
using System.Collections.Generic;
using System.Text;
using OtoparkKutuphanesi;
namespace algoproje1
{
    public static class VeriDeposu
    {
        public static List<ParkAlani> ParkListesi = new List<ParkAlani>();
        public static List<Rezervasyon> RezervasyonListesi = new List<Rezervasyon>();
        private static bool baslangicVerileriYuklendi = false;
        public static void BaslangicVerileriniYukle()
        {
            if (baslangicVerileriYuklendi)
            {
                return;
            }
            OtoparkSahibi sahip1 = new OtoparkSahibi(1, "Mehmet Berker Çakır", "Çakır Otoparkçılık");
            OtoparkSahibi sahip2 = new OtoparkSahibi(2, "Koray Alabacak", "Alabacak A.Ş.");
            SarjIstasyonu sarj1 = new SarjIstasyonu(1, "AC Fast", 50);
            ParkAlani p1 = new ParkAlani(1, "Çankaya Otoparkı", 100, sahip1, sarj1);
            ParkAlani p2 = new ParkAlani(2, "Balçova Kapalı Otopark", 120, sahip2, null);
            ParkListesi.Add(p1);
            ParkListesi.Add(p2);
            baslangicVerileriYuklendi = true;
        }
    }
}