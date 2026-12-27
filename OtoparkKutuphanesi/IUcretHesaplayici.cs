using System;
using System.Collections.Generic;
using System.Text;
namespace OtoparkKutuphanesi
{
    public interface IUcretHesaplayici
    {
        int Hesapla(ParkAlani parkAlani, DateTime baslangic, DateTime bitis, bool sarjHizmetiAlindiMi);
    }
    public abstract class TemelUcretHesaplayici : IUcretHesaplayici
    {
        protected int GunSayisiHesapla(DateTime baslangic, DateTime bitis)
        {
            TimeSpan sure = bitis.Date - baslangic.Date;
            int gun = sure.Days;
            if (gun <= 0)
            {
                gun = 1;
            }
            return gun;
        }
        public virtual int Hesapla(ParkAlani parkAlani, DateTime baslangic, DateTime bitis, bool sarjHizmetiAlindiMi)
        {
            int gun = GunSayisiHesapla(baslangic, bitis);
            int parkTutari = gun * 24 * parkAlani.SaatlikUcret;
            return parkTutari;
        }
    }
    public class StandartParkHesaplayici : TemelUcretHesaplayici
    {
        public override int Hesapla(ParkAlani parkAlani, DateTime baslangic, DateTime bitis, bool sarjHizmetiAlindiMi)
        {
            return base.Hesapla(parkAlani, baslangic, bitis, false);
        }
    }
    public class SarjliParkHesaplayici : TemelUcretHesaplayici
    {
        public override int Hesapla(ParkAlani parkAlani, DateTime baslangic, DateTime bitis, bool sarjHizmetiAlindiMi)
        {
            int gun = GunSayisiHesapla(baslangic, bitis);
            int parkTutari = base.Hesapla(parkAlani, baslangic, bitis, sarjHizmetiAlindiMi);
            int sarjTutari = 0;
            if (sarjHizmetiAlindiMi && parkAlani.SarjUnitesi != null)
            {
                sarjTutari = gun * parkAlani.SarjUnitesi.BirimFiyat;
            }
            return parkTutari + sarjTutari;
        }
    }
}