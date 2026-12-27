using OtoparkKutuphanesi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OtoparkKutuphanesi
{
    public class Rezervasyon
    {
        public int Id { get; set; }
        public Surucu SurucuInfo { get; set; }
        public ParkAlani ParkAlaniInfo { get; set; }
        public DateTime BaslangicZamani { get; set; }
        public DateTime BitisZamani { get; set; }
        public bool SarjHizmetiAlindiMi { get; set; }
        public int ToplamTutar { get; private set; }
        public IUcretHesaplayici UcretHesaplayici { get; private set; }
        public string SurucuAdPlaka
        {
            get
            {
                if (SurucuInfo != null)
                {
                    return SurucuInfo.AdSoyad + " (" + SurucuInfo.Plaka + ")";
                }
                return "";
            }
        }
        public string OtoparkKonum
        {
            get
            {
                if (ParkAlaniInfo != null)
                {
                    return ParkAlaniInfo.Konum;
                }
                return "";
            }
        }
        public Rezervasyon(
            int id,
            Surucu surucu,
            ParkAlani parkAlani,
            DateTime baslangic,
            DateTime bitis,
            bool sarjOlsunMu,
            IUcretHesaplayici hesaplayici = null)
        {
            Id = id;
            SurucuInfo = surucu;
            ParkAlaniInfo = parkAlani;
            BaslangicZamani = baslangic;
            BitisZamani = bitis;
            SarjHizmetiAlindiMi = sarjOlsunMu;

            if (hesaplayici != null)
            {
                UcretHesaplayici = hesaplayici;
            }
            else if (sarjOlsunMu)
            {
                UcretHesaplayici = new SarjliParkHesaplayici();
            }
            else
            {
                UcretHesaplayici = new StandartParkHesaplayici();
            }

            ToplamTutar = HesaplaToplamTutar();
        }
        private int HesaplaToplamTutar()
        {
            return UcretHesaplayici.Hesapla(
                ParkAlaniInfo,
                BaslangicZamani,
                BitisZamani,
                SarjHizmetiAlindiMi
            );
        }
    }
}