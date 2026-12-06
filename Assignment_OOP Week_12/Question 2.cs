using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Assignment_OOP
{
    public partial class Form2 : Form
    {
        List<Hayvan> hayvanlar = new List<Hayvan>();

        public Form2()
        {
            InitializeComponent();
            cmbHayvanTuru.SelectedIndex = 0;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHayvanAdi.Text))
            {
                MessageBox.Show("Lütfen hayvan adını girin.");
                return;
            }

            string tur = cmbHayvanTuru.SelectedItem?.ToString() ?? "Köpek";
            string ad = txtHayvanAdi.Text;

            Hayvan yeniHayvan;
            if (tur == "Köpek")
            {
                yeniHayvan = new Kopek(ad);
            }
            else
            {
                yeniHayvan = new Ordek(ad);
            }

            hayvanlar.Add(yeniHayvan);
            lstHayvanlar.Items.Add($"{ad} ({tur})");
            txtHayvanAdi.Clear();
        }

        private void btnSesCikar_Click(object sender, EventArgs e)
        {
            if (lstHayvanlar.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen listeden bir hayvan seçin.");
                return;
            }

            Hayvan seciliHayvan = hayvanlar[lstHayvanlar.SelectedIndex];
            lblSesSonuc.Text = "Çalınan Ses: " + seciliHayvan.SesCikar();
        }
    }
}