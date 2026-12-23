using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KargoUygulamasi.Classes;

namespace KargoUygulamasi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            try
            {
                string alici = txtAlici.Text;
                double agirlik = Convert.ToDouble(txtAgirlik.Text);

                Kargo kargo;

                string kargoTuru;

                if (rbHizli.Checked)
                {

                    kargo = new HizliKargo(alici, agirlik);

                    kargoTuru = "Hızlı Kargo";

                }

                else
                {

                    kargo = new StandartKargo(alici, agirlik);

                    kargoTuru = "Standart Kargo";

                }

                double toplamUcret = kargo.UcretHesapla();

                    lblSonuc.Text =

                    $"Alıcı: {kargo.AliciAdi} | Tür: {kargoTuru}\n" +

                    $"Ağırlık: {kargo.AgirlikKg:0.##} kg\n" +

                    $"Toplam Ücret: {toplamUcret.ToString("C2")}";

            }
            catch (FormatException)
            {

                MessageBox.Show("Lütfen ağırlık alanına geçerli bir sayı giriniz.","Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }
    }
}
