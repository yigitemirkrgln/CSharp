using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KargoUygulamasi.Classes
{
    public class StandartKargo : Kargo
    {
        public StandartKargo(string aliciAdi, double agirlikKg) : base (aliciAdi, agirlikKg)
        {

        }

        public override double UcretHesapla()
        {
            return base.UcretHesapla() + 15.0;
        }


    }
}
