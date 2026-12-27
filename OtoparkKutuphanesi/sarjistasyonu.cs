using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtoparkKutuphanesi
{
    public class SarjIstasyonu
    {
        private int birimFiyat;
        public int Id { get; set; }
        public string SarjTipi { get; set; }
        public int BirimFiyat
        {
            get { return birimFiyat; }
            set
            {
                if (value > 0)
                    birimFiyat = value;
                else
                    birimFiyat = 10;
            }
        }
        public SarjIstasyonu(int id, string sarjTipi, int birimFiyat)
        {
            this.Id = id;
            this.SarjTipi = sarjTipi;
            this.BirimFiyat = birimFiyat;
        }
    }
}
