using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OkulOgrenci.Classes
{
    public class Login
    {

        public enum DefaultAd
        {
            Yonetici,
            yonetici
        }

        public enum DefaultParola
        {
            Yonetici1234,yonetici1234
        }
        private string _kullaniciAdi, _kullaniciParola, _kullaniciId;

        public string KullaniciAdi
        {
            get
            {
                return _kullaniciAdi;
            }
            set
            {
                if (_kullaniciAdi.Length < 0)
                {
                    value = string.Empty;
                }
            }
        }

        public string KullaniciParola
        {
            get
            {
                return _kullaniciParola;
            }
            set
            {
                if (_kullaniciParola.Length < 8)
                {
                    value = string.Empty;
                }
            }
        }

        public string KullaniciID
        {
            get
            {
                return _kullaniciId;
            }
            set
            {
                value = _kullaniciId;
            }
        }
    }
}
