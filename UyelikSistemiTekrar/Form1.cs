using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UyelikSistemi.Classes;

namespace UyelikSistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        List<Uyelik> uyelikler = new List<Uyelik>();
        
        private void btnUyeOl_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUyeAdi.Text) || !int.TryParse(txtAySayisi.Text, out int aySayisi) || aySayisi <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir üye adı ve ay sayısı giriniz.","Hata",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            string uyeAdi = txtUyeAdi.Text;
            Uyelik uyelik;
            Uyelik.UyelikTipi uyelikTipi = (Uyelik.UyelikTipi)cmbUyelikTuru.SelectedItem;

            if (uyelikTipi == Uyelik.UyelikTipi.Standart)
            {
                uyelik = new StandartUyelik(uyeAdi, aySayisi);
            }
            else if (uyelikTipi == Uyelik.UyelikTipi.Pro)
            {
                uyelik = new ProUyelik(uyeAdi, aySayisi);
            }
            else
            {
                uyelik = new Uyelik(uyeAdi, aySayisi);
            }

            uyelik.UcretHesapla();

            uyelikler.Add(uyelik);
            dgvVeriler.DataSource = null;
            dgvVeriler.DataSource = uyelikler;

            txtUyeAdi.Clear();
            txtAySayisi.Clear();
            cmbUyelikTuru.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbUyelikTuru.DataSource = Enum.GetValues(typeof(Uyelik.UyelikTipi));

        }
    }
}
