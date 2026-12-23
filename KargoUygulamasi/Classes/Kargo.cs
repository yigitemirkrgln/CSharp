using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KargoUygulamasi.Classes
{
    public class Kargo
    {
        private double _agirlikKg;

        public string AliciAdi { get; set; }

        public double AgirlikKg
        {
            get
            {
                return _agirlikKg;
            }

            set
            {
                if (value <= 0)
                {
                    _agirlikKg = 1.0;
                }
                else
                {
                    _agirlikKg = value;
                }
            }
        }

        public Kargo(string aliciAdi, double agirlikKg)
        {
            AliciAdi = string.IsNullOrWhiteSpace(aliciAdi) ? "Alıcı Belirtilmedi" : aliciAdi.Trim();
            AgirlikKg = agirlikKg;
        }

        public virtual double UcretHesapla()
        {
            return 25 + (AgirlikKg * 10);
        }
    }
}
