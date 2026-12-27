using OtoparkKutuphanesi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtoparkKutuphanesi
{
    public class Surucu : Kullanici
    {
        public string Plaka { get; set; }
        public bool ElektrikliAracMi { get; set; }
        public Surucu(int id, string adSoyad, string plaka, bool elektrikliAracMi) : base(id, adSoyad)
        {
            this.Plaka = plaka;
            this.ElektrikliAracMi = elektrikliAracMi;
        }
        public override string RolBilgisiGetir()
        {
            string aracTipi;
            if (ElektrikliAracMi)
            {
                aracTipi = "Elektrikli Araç";
            }
            else
            {
                aracTipi = "Standart Araç";
            }
            return $"Sürücü: {AdSoyad} - Plaka: {Plaka} ({aracTipi})";
        }
    }
}