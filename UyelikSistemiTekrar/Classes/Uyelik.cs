using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UyelikSistemi
{
    public class Uyelik
    {
        public enum UyelikTipi
        {
            Temel = 1,
            Standart = 2,
            Pro = 3
        }

        public double Ucret { get; set; }
        public string UyelikTuru { get; set; }
        public string UyeAdi { get; set; }
        public int AySayisi { get; set; }

        protected double TemelAylikUcret { get; set; } = 100;

        public Uyelik(string uyeAdi, int aySayisi)
        {
            UyeAdi = uyeAdi;
            AySayisi = aySayisi;
            UyelikTuru = "Temel";
        }

        public virtual double UcretHesapla()
        {
            Ucret = TemelAylikUcret * AySayisi;
            return Ucret;
        }
    }
}
