using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiletSatis.Classes
{
    public class OgrenciBileti : Bilet
    {
        public OgrenciBileti(int biletAdedi) : base(biletAdedi)
        {

        }

        public override double UcretHesapla()
        {
            return base.UcretHesapla()* 0.75;
        }
    }
}
