using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtoparkKutuphanesi
{
    public class ParkAlani
    {
        private int saatlikUcret;
        public int Id { get; set; }
        public string Konum { get; set; }
        public int SaatlikUcret
        {
            get { return saatlikUcret; }
            set
            {
                if (value > 0) saatlikUcret = value;
                else saatlikUcret = 10;
            }
        }
        public string Durum { get; set; }
        public OtoparkSahibi SahipInfo { get; set; }
        public SarjIstasyonu SarjUnitesi { get; set; }
        public ParkAlani(int id, string konum, int saatlikUcret, OtoparkSahibi sahipInfo, SarjIstasyonu sarjUnitesi)
        {
            this.Id = id;
            this.Konum = konum;
            this.SaatlikUcret = saatlikUcret;
            this.Durum = "Boş";
            this.SahipInfo = sahipInfo;
            this.SarjUnitesi = sarjUnitesi;
        }
        public ParkAlani(int id, string konum, int saatlikUcret, OtoparkSahibi sahipInfo)
        {
            this.Id = id;
            this.Konum = konum;
            this.SaatlikUcret = saatlikUcret;
            this.Durum = "Boş";
            this.SahipInfo = sahipInfo;
            this.SarjUnitesi = null;
        }
        public string SahipBilgisiGetir()
        {
            if (SahipInfo != null)
                return SahipInfo.AdSoyad + " (" + SahipInfo.SirketAdi + ")";
            else
                return "Bilinmiyor";
        }
        public string SarjBilgisiGetir()
        {
            if (SarjUnitesi != null)
                return SarjUnitesi.SarjTipi + " (" + SarjUnitesi.BirimFiyat + " TL)";
            else
                return "Yok";
        }
    }
}