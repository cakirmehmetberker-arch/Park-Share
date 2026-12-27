using OtoparkKutuphanesi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OtoparkKutuphanesi
{
    public class OtoparkSahibi : Kullanici
    {
        public string SirketAdi { get; set; }
        public OtoparkSahibi(int id, string adSoyad, string sirketAdi) : base(id, adSoyad)
        {
            this.SirketAdi = sirketAdi;
        }
        public override string RolBilgisiGetir()
        {
            return $"Otopark Sahibi: {AdSoyad} - Şirket: {SirketAdi}";
        }
    }
}

