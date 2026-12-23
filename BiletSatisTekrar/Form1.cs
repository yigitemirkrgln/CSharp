using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BiletSatis.Classes;

namespace BiletSatis
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSatisEkle_Click(object sender, EventArgs e)
        {
            string filmAdi = cmbFilmAdi.SelectedItem.ToString();
            int biletAdedi = Convert.ToInt32(cmbBiletAdedi.SelectedItem);
            string biletTuru;

            Bilet bilet;

            if (cmbBiletTuru.SelectedItem.ToString() == "Öğrenci Bileti (İndirimli)")
            {
                biletTuru = "Öğrenci Bileti";
                bilet = new OgrenciBileti(biletAdedi);
            }
            else if (cmbBiletTuru.SelectedItem.ToString() == "VIP Bilet (Ek Ücret)")
            {
                biletTuru = "VIP Bilet";
                bilet = new VIPbilet(biletAdedi);
            }
            else
            {
                biletTuru = "Standart Bilet";
                bilet = new Bilet(biletAdedi);
            }

            double ucret = bilet.UcretHesapla();

            lbKayit.Items.Add($"Seçilen Film : {filmAdi}");
            lbKayit.Items.Add($"Bilet Adedi : {biletAdedi}");
            lbKayit.Items.Add($"Bilet Türü : {biletTuru}");
            lbKayit.Items.Add($"Ücret : {ucret}");

            cmbBiletAdedi.SelectedIndex = 0;
            cmbFilmAdi.SelectedIndex = 0;
            cmbBiletTuru.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbBiletAdedi.SelectedIndex = 0;
            cmbFilmAdi.SelectedIndex = 0;
            cmbBiletTuru.SelectedIndex = 0;
        }
    }
}
