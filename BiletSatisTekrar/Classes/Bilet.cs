using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiletSatis.Classes
{
    public class Bilet
    {
        private int biletAdedi;

        public int BiletAdedi
        {
            get 
            {
                return biletAdedi;
            }

            set
            {
                if (value <=0)
                {
                    biletAdedi = 1;
                }
                else
                {
                    biletAdedi = value;
                }
            }
        }

        public Bilet(int biletAdedi)
        {
            this.biletAdedi = biletAdedi;
        }

        public virtual double UcretHesapla()
        {
            return biletAdedi * 200;
        }
    }
}
