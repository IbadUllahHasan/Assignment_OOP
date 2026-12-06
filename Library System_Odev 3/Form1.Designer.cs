namespace Library_System_Odev_3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            groupBoxKitapBilgileri = new GroupBox();
            btnTemizle = new Button();
            btnListele = new Button();
            btnEkle = new Button();
            chkOdunc = new CheckBox();
            numSayfaSayisi = new NumericUpDown();
            cmbKategori = new ComboBox();
            txtYazar = new TextBox();
            txtKitapAdi = new TextBox();
            lblOdunc = new Label();
            lblSayfa = new Label();
            lblKategori = new Label();
            lblYazar = new Label();
            lblKitapAdi = new Label();
            groupBoxArama = new GroupBox();
            btnAra = new Button();
            txtAranan = new TextBox();
            groupBoxKategoriListesi = new GroupBox();
            btnSil = new Button();
            listKategoriler = new ListBox();
            groupBoxKitapListesi = new GroupBox();
            dataGridView1 = new DataGridView();
            groupBoxKitapBilgileri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSayfaSayisi).BeginInit();
            groupBoxArama.SuspendLayout();
            groupBoxKategoriListesi.SuspendLayout();
            groupBoxKitapListesi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBoxKitapBilgileri
            // 
            groupBoxKitapBilgileri.Controls.Add(btnTemizle);
            groupBoxKitapBilgileri.Controls.Add(btnListele);
            groupBoxKitapBilgileri.Controls.Add(btnEkle);
            groupBoxKitapBilgileri.Controls.Add(chkOdunc);
            groupBoxKitapBilgileri.Controls.Add(numSayfaSayisi);
            groupBoxKitapBilgileri.Controls.Add(cmbKategori);
            groupBoxKitapBilgileri.Controls.Add(txtYazar);
            groupBoxKitapBilgileri.Controls.Add(txtKitapAdi);
            groupBoxKitapBilgileri.Controls.Add(lblOdunc);
            groupBoxKitapBilgileri.Controls.Add(lblSayfa);
            groupBoxKitapBilgileri.Controls.Add(lblKategori);
            groupBoxKitapBilgileri.Controls.Add(lblYazar);
            groupBoxKitapBilgileri.Controls.Add(lblKitapAdi);
            groupBoxKitapBilgileri.Location = new Point(12, 12);
            groupBoxKitapBilgileri.Name = "groupBoxKitapBilgileri";
            groupBoxKitapBilgileri.Size = new Size(500, 250);
            groupBoxKitapBilgileri.TabIndex = 0;
            groupBoxKitapBilgileri.TabStop = false;
            groupBoxKitapBilgileri.Text = "Kitap Bilgileri";
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(340, 202);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(145, 34);
            btnTemizle.TabIndex = 7;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(177, 202);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(145, 34);
            btnListele.TabIndex = 6;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(15, 202);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(145, 34);
            btnEkle.TabIndex = 5;
            btnEkle.Text = "+ Kitap Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            // 
            // chkOdunc
            // 
            chkOdunc.AutoSize = true;
            chkOdunc.Location = new Point(137, 165);
            chkOdunc.Name = "chkOdunc";
            chkOdunc.Size = new Size(54, 23);
            chkOdunc.TabIndex = 4;
            chkOdunc.Text = "Evet";
            chkOdunc.UseVisualStyleBackColor = true;
            // 
            // numSayfaSayisi
            // 
            numSayfaSayisi.Location = new Point(120, 130);
            numSayfaSayisi.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            numSayfaSayisi.Name = "numSayfaSayisi";
            numSayfaSayisi.Size = new Size(120, 25);
            numSayfaSayisi.TabIndex = 3;
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(120, 93);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(365, 25);
            cmbKategori.TabIndex = 2;
            // 
            // txtYazar
            // 
            txtYazar.Location = new Point(120, 58);
            txtYazar.Name = "txtYazar";
            txtYazar.Size = new Size(365, 25);
            txtYazar.TabIndex = 1;
            // 
            // txtKitapAdi
            // 
            txtKitapAdi.Location = new Point(120, 24);
            txtKitapAdi.Name = "txtKitapAdi";
            txtKitapAdi.Size = new Size(365, 25);
            txtKitapAdi.TabIndex = 0;
            // 
            // lblOdunc
            // 
            lblOdunc.AutoSize = true;
            lblOdunc.Location = new Point(15, 167);
            lblOdunc.Name = "lblOdunc";
            lblOdunc.Size = new Size(116, 19);
            lblOdunc.TabIndex = 8;
            lblOdunc.Text = "Ödünç Verildi mi?";
            // 
            // lblSayfa
            // 
            lblSayfa.AutoSize = true;
            lblSayfa.Location = new Point(15, 132);
            lblSayfa.Name = "lblSayfa";
            lblSayfa.Size = new Size(81, 19);
            lblSayfa.TabIndex = 9;
            lblSayfa.Text = "Sayfa Sayısı:";
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(15, 97);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(63, 19);
            lblKategori.TabIndex = 10;
            lblKategori.Text = "Kategori:";
            // 
            // lblYazar
            // 
            lblYazar.AutoSize = true;
            lblYazar.Location = new Point(15, 62);
            lblYazar.Name = "lblYazar";
            lblYazar.Size = new Size(44, 19);
            lblYazar.TabIndex = 11;
            lblYazar.Text = "Yazar:";
            // 
            // lblKitapAdi
            // 
            lblKitapAdi.AutoSize = true;
            lblKitapAdi.Location = new Point(15, 27);
            lblKitapAdi.Name = "lblKitapAdi";
            lblKitapAdi.Size = new Size(67, 19);
            lblKitapAdi.TabIndex = 12;
            lblKitapAdi.Text = "Kitap Adı:";
            // 
            // groupBoxArama
            // 
            groupBoxArama.Controls.Add(btnAra);
            groupBoxArama.Controls.Add(txtAranan);
            groupBoxArama.Location = new Point(525, 12);
            groupBoxArama.Name = "groupBoxArama";
            groupBoxArama.Size = new Size(290, 75);
            groupBoxArama.TabIndex = 1;
            groupBoxArama.TabStop = false;
            groupBoxArama.Text = "Arama";
            // 
            // btnAra
            // 
            btnAra.Location = new Point(210, 26);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(65, 27);
            btnAra.TabIndex = 1;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            // 
            // txtAranan
            // 
            txtAranan.Location = new Point(15, 27);
            txtAranan.Name = "txtAranan";
            txtAranan.Size = new Size(185, 25);
            txtAranan.TabIndex = 0;
            txtAranan.TextChanged += txtAranan_TextChanged;
            // 
            // groupBoxKategoriListesi
            // 
            groupBoxKategoriListesi.Controls.Add(btnSil);
            groupBoxKategoriListesi.Controls.Add(listKategoriler);
            groupBoxKategoriListesi.Location = new Point(525, 95);
            groupBoxKategoriListesi.Name = "groupBoxKategoriListesi";
            groupBoxKategoriListesi.Size = new Size(290, 167);
            groupBoxKategoriListesi.TabIndex = 2;
            groupBoxKategoriListesi.TabStop = false;
            groupBoxKategoriListesi.Text = "Kategori Listesi";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(15, 122);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(260, 33);
            btnSil.TabIndex = 1;
            btnSil.Text = "Seçili Kitabı Sil";
            btnSil.UseVisualStyleBackColor = true;
            // 
            // listKategoriler
            // 
            listKategoriler.FormattingEnabled = true;
            listKategoriler.Location = new Point(15, 24);
            listKategoriler.Name = "listKategoriler";
            listKategoriler.Size = new Size(260, 72);
            listKategoriler.TabIndex = 0;
            // 
            // groupBoxKitapListesi
            // 
            groupBoxKitapListesi.Controls.Add(dataGridView1);
            groupBoxKitapListesi.Location = new Point(12, 270);
            groupBoxKitapListesi.Name = "groupBoxKitapListesi";
            groupBoxKitapListesi.Size = new Size(803, 285);
            groupBoxKitapListesi.TabIndex = 3;
            groupBoxKitapListesi.TabStop = false;
            groupBoxKitapListesi.Text = "Kitap Listesi";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(15, 25);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 24;
            dataGridView1.Size = new Size(770, 243);
            dataGridView1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(827, 567);
            Controls.Add(groupBoxKitapListesi);
            Controls.Add(groupBoxKategoriListesi);
            Controls.Add(groupBoxArama);
            Controls.Add(groupBoxKitapBilgileri);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kütüphane Kitap Takip Sistemi";
            groupBoxKitapBilgileri.ResumeLayout(false);
            groupBoxKitapBilgileri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSayfaSayisi).EndInit();
            groupBoxArama.ResumeLayout(false);
            groupBoxArama.PerformLayout();
            groupBoxKategoriListesi.ResumeLayout(false);
            groupBoxKitapListesi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);

        }

        private System.Windows.Forms.GroupBox groupBoxKitapBilgileri;
        private System.Windows.Forms.GroupBox groupBoxArama;
        private System.Windows.Forms.GroupBox groupBoxKategoriListesi;
        private System.Windows.Forms.GroupBox groupBoxKitapListesi;
        private System.Windows.Forms.TextBox txtKitapAdi;
        private System.Windows.Forms.TextBox txtYazar;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.NumericUpDown numSayfaSayisi;
        private System.Windows.Forms.CheckBox chkOdunc;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.TextBox txtAranan;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.ListBox listKategoriler;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblKitapAdi;
        private System.Windows.Forms.Label lblYazar;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.Label lblSayfa;
        private System.Windows.Forms.Label lblOdunc;
    }
}