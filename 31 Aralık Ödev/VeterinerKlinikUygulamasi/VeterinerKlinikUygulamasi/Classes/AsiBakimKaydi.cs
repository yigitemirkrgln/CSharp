using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinerKlinikUygulamasi.Classes
{
    public class AsiBakimKaydi : BakimKaydi
    {
        public AsiBakimKaydi(string hayvanAdi, int seansSayisi) : base(hayvanAdi, seansSayisi)
        {
           
        }
        public override string IslemTuruGetir()
        {
            return "Aşı ve Parazit Kontrolü";
        }
        public override string KapsamBilgisi()
        {
            return base.KapsamBilgisi() + " + Karnelik İşleme";
        }
        public override double UcretHesapla()
        {
            return base.UcretHesapla() * 1.25;
        }   


    }
}
