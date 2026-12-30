using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinerKlinikUygulamasi.Classes
{
    public class OperasyonBakimKaydi : BakimKaydi
    {
        
        public OperasyonBakimKaydi(string hayvanAdi, int seansSayisi) : base(hayvanAdi, seansSayisi)
        {
          
        }
        public override string IslemTuruGetir()
        {
            return "Operasyon/Ameliyat";
        }
        public override string KapsamBilgisi()
        {
            return "Anestezi Hazırlığı + Müdahale + Kontrol";
        }
        public override double UcretHesapla()
        {
            return (base.UcretHesapla() * 1.70) + 2000.0;
        }
    
    }
}
