using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinerKlinikUygulamasi.Classes
{
    public class BakimKaydi
    {
        private int _seansSayisi;

        public string HayvanAdi { get; set; }

        public int SeansSayisi { get => _seansSayisi; set => _seansSayisi = value <= 0 ? 1 : value; }

        public BakimKaydi(string hayvanAdi, int seansSayisi)
        {
            HayvanAdi = string.IsNullOrWhiteSpace(hayvanAdi) ? "Hayvan Adı Girilmedi" : hayvanAdi.Trim();
            SeansSayisi = seansSayisi;
        }

        public virtual string IslemTuruGetir()
        {
            return "Genel Muayene";
        }

        public virtual string KapsamBilgisi()
        {
            return "Fiziksel Kontrol ve Kayıt";
        }

        public virtual double UcretHesapla()
        {
            return SeansSayisi * 900.0;
        }

        public virtual string OzetGetir()
        {
            return $"{HayvanAdi} | {IslemTuruGetir()} | {SeansSayisi} seans | {UcretHesapla():N2} TL";
        }


    }
}
