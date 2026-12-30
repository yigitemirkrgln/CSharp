using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VeterinerKlinikUygulamasi.Classes;

namespace VeterinerKlinikUygulamasi
{
    public partial class Form1 : Form
    {

        List<BakimKaydi> kayitList = new List<BakimKaydi>();
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbIslemTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIslemTuru.Items.Clear();
            cmbIslemTuru.Items.AddRange(new object[]
            {  "Seçiniz",
               "Genel Muayene",
               "Aşı ve Parazit Bakımı",
               "Operasyon / Müdahale"
            }
            );
            cmbIslemTuru.SelectedIndex = 0;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbIslemTuru.SelectedIndex == 0)
            {
                MessageBox.Show("Lütfen işlem türünü seçiniz.","Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtSeansSayisi.Text.Trim(), out int seansSayisi))
            {
                MessageBox.Show("Lütfen geçerli bir seans sayısı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSeansSayisi.Focus();
                return;
            }

            string hayvanAdi = txtHayvanAdi.Text.Trim();
            string islemTuru = cmbIslemTuru.SelectedItem.ToString();

            BakimKaydi yeniKayit;

            switch (islemTuru)
            {
                case "Aşı ve Parazit Bakımı":
                    yeniKayit = new AsiBakimKaydi(hayvanAdi, seansSayisi);
                    break;

                case "Operasyon / Müdahale":
                    yeniKayit = new OperasyonBakimKaydi(hayvanAdi, seansSayisi);
                    break;

                default:
                    yeniKayit = new BakimKaydi(hayvanAdi, seansSayisi);
                    break;
            }

            kayitList.Add(yeniKayit);
            lstKayitlar.Items.Add(yeniKayit.OzetGetir());

            lblSonuc.Text = $"{yeniKayit.HayvanAdi} - {yeniKayit.IslemTuruGetir()} " +
                            $"({yeniKayit.KapsamBilgisi()}) | Tutar: {yeniKayit.UcretHesapla():N2} TL";

            lblToplamTahsilat.Text = $"Toplam Tahsilat: {ToplamTahsilat():N2} TL";

            FormuTemizle();
        }

        private double ToplamTahsilat()
        {
            double toplam = 0;
            foreach (BakimKaydi kayit in kayitList)
            {
                toplam += kayit.UcretHesapla();
            }
            return toplam;
        }

        private void FormuTemizle()
        {
            txtHayvanAdi.Clear();
            txtSeansSayisi.Clear();
            cmbIslemTuru.SelectedIndex = 0;
            txtHayvanAdi.Focus();
        }
    }
}
