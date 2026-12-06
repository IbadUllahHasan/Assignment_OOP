using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_System_Odev_3
{
    public partial class Form1 : Form
    {
        // Küresel kitap listesi (Sınıf nesnelerini tutar)
        List<Kitap> kutupHaneListesi = new List<Kitap>();

        public Form1()
        {
            InitializeComponent();

            // Kategori listelerini doldurma
            string[] kategoriler = { "Roman", "Bilim", "Tarih", "Teknoloji", "Eğitim" };
            cmbKategori.Items.AddRange(kategoriler);
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;

            listKategoriler.Items.AddRange(kategoriler);

            // Tablo kolonlarını hazırlama
            GridSutunlariniAyarla();

            // Buton olay bağlamaları
            btnEkle.Click += btnEkle_Click;
            btnListele.Click += btnListele_Click;
            btnTemizle.Click += btnTemizle_Click;
            btnSil.Click += btnSil_Click;
            btnAra.Click += btnAra_Click;
        }

        private void GridSutunlariniAyarla()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "KitapAdi", HeaderText = "Kitap Adı", Width = 175 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Yazari", HeaderText = "Yazar", Width = 150 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Kategorisi", HeaderText = "Kategori", Width = 120 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SayfaSayisi", HeaderText = "Sayfa Sayısı", Width = 100 });

            DataGridViewTextBoxColumn oduncCol = new DataGridViewTextBoxColumn();
            oduncCol.Name = "OduncDurumuText";
            oduncCol.HeaderText = "Ödünç Durumu";
            oduncCol.Width = 145;
            dataGridView1.Columns.Add(oduncCol);

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
        }

        private void ListeyiEkranaBas(List<Kitap> liste)
        {
            dataGridView1.Rows.Clear();
            foreach (Kitap k in liste)
            {
                string durum = "Kütüphanede";
                if (k.OduncDurumu)
                {
                    durum = "Ödünçte";
                }
                dataGridView1.Rows.Add(k.KitapAdi, k.Yazari, k.Kategorisi, k.SayfaSayisi, durum);
            }
        }

        // 1. KİTAP EKLE
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKitapAdi.Text))
            {
                MessageBox.Show("Lütfen kitap adını giriniz!");
                return;
            }

            Kitap yeniKitap = new Kitap();
            yeniKitap.KitapAdi = txtKitapAdi.Text;
            yeniKitap.Yazari = txtYazar.Text;
            yeniKitap.Kategorisi = cmbKategori.SelectedItem?.ToString() ?? "Roman";
            yeniKitap.SayfaSayisi = (int)numSayfaSayisi.Value;
            yeniKitap.OduncDurumu = chkOdunc.Checked;

            kutupHaneListesi.Add(yeniKitap);
            ListeyiEkranaBas(kutupHaneListesi);

            MessageBox.Show("Kitap başarıyla eklendi!");
            FormuTemizle();
        }

        // 2. LİSTELE
        private void btnListele_Click(object sender, EventArgs e)
        {
            ListeyiEkranaBas(kutupHaneListesi);
        }

        // 3. TEMİZLE
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void FormuTemizle()
        {
            txtKitapAdi.Clear();
            txtYazar.Clear();
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            numSayfaSayisi.Value = 0;
            chkOdunc.Checked = false;
            txtKitapAdi.Focus();
        }

        // 4. SEÇİLİ KİTABI SİL
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int secilenIndex = dataGridView1.SelectedRows[0].Index;
                kutupHaneListesi.RemoveAt(secilenIndex);
                ListeyiEkranaBas(kutupHaneListesi);

                MessageBox.Show("Seçilen kitap silindi.");
            }
            else
            {
                MessageBox.Show("Lütfen listeden silmek için bir kitap seçin!");
            }
        }

        // 5. ARA
        private void btnAra_Click(object sender, EventArgs e)
        {
            string aranan = txtAranan.Text.ToLower();
            List<Kitap> filtrelenmisListe = new List<Kitap>();

            foreach (Kitap k in kutupHaneListesi)
            {
                if (k.KitapAdi.ToLower().Contains(aranan) || k.Yazari.ToLower().Contains(aranan))
                {
                    filtrelenmisListe.Add(k);
                }
            }

            ListeyiEkranaBas(filtrelenmisListe);
        }

        private void txtAranan_TextChanged(object sender, EventArgs e)
        {
            string aranan = txtAranan.Text.ToLower();
            List<Kitap> filtrelenmisListe = new List<Kitap>();

            foreach (Kitap k in kutupHaneListesi)
            {
                if (k.KitapAdi.ToLower().Contains(aranan) || k.Yazari.ToLower().Contains(aranan))
                {
                    filtrelenmisListe.Add(k);
                }
            }

            ListeyiEkranaBas(filtrelenmisListe);
        }
    }
}