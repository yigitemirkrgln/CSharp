using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UyelikSistemi.Classes
{
    public class StandartUyelik : Uyelik
    {
        public StandartUyelik(string uyeAdi, int aySayisi) : base(uyeAdi, aySayisi)
        {
            UyelikTuru = "Standart";
        }

        public override double UcretHesapla()
        {
            Ucret = (TemelAylikUcret + 50) * AySayisi;
            return Ucret;
        }
    }
}
