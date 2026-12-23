using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UyelikSistemi.Classes
{
    public class ProUyelik : Uyelik
    {
        public ProUyelik(string uyeAdi, int aySayisi) : base(uyeAdi, aySayisi)
        {
            UyelikTuru = "Pro";
        }

        public override double UcretHesapla()
        {
            Ucret = (TemelAylikUcret + 150) * AySayisi;
            return Ucret;
        }
    }
}
