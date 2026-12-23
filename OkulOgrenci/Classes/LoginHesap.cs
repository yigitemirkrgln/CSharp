using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OkulOgrenci.Classes
{
    public class LoginHesap : Login
    {

        public enum CinsiyetEK
        {
            Erkek,
            Kadın
        }
        public LoginHesap() 
        {

        }
        private string _ad, _soyad, _tc, _mail, _cinsiyet, _sinif;

        public string Ad { get => _ad; set => _ad = value; }
        public string Soyad { get => _soyad; set => _soyad = value; }
        public string Tc { get => _tc; set => _tc = value; }
        public string Mail { get => _mail; set => _mail = value; }
        public string Cinsiyet { get => _cinsiyet; set => _cinsiyet = value; }
        public string Sinif { get => _sinif; set => _sinif = value; }
    }
}
