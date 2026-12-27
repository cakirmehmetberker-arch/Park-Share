using System;
using System.Collections.Generic;
using System.Text;
namespace OtoparkKutuphanesi
{
    public abstract class Kullanici
    {
        private int id;
        private string adSoyad;
        public int Id
        {
            get { return id; }
            set
            {
                if (value > 0)
                {
                    id = value;
                }
                else
                {
                    id = 1;
                }
            }
        }
        public string AdSoyad
        {
            get { return adSoyad; }
            set { adSoyad = value; }
        }
        protected Kullanici(int id, string adSoyad)
        {
            this.Id = id;
            this.AdSoyad = adSoyad;
        }
        public abstract string RolBilgisiGetir();
    }
}
