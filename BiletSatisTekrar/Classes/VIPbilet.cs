using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiletSatis.Classes
{
    public class VIPbilet : Bilet
    {
        public VIPbilet(int biletAdedi) : base(biletAdedi)
        {

        }

        public override double UcretHesapla()
        {
            return (base.UcretHesapla() * 1.60)+150;

        }
    }
}
