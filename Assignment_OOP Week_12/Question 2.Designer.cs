using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Assignment_OOP
{
    partial class Form2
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblHayvanTuru = new System.Windows.Forms.Label();
            cmbHayvanTuru = new System.Windows.Forms.ComboBox();
            lblHayvanAdi = new System.Windows.Forms.Label();
            txtHayvanAdi = new System.Windows.Forms.TextBox();
            btnKaydet = new System.Windows.Forms.Button();
            lstHayvanlar = new System.Windows.Forms.ListBox();
            btnSesCikar = new System.Windows.Forms.Button();
            lblSesSonuc = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // lblHayvanTuru
            // 
            lblHayvanTuru.AutoSize = true;
            lblHayvanTuru.Location = new System.Drawing.Point(30, 30);
            lblHayvanTuru.Name = "lblHayvanTuru";
            lblHayvanTuru.Size = new System.Drawing.Size(94, 20);
            lblHayvanTuru.TabIndex = 0;
            lblHayvanTuru.Text = "Hayvan Türü:";
            // 
            // cmbHayvanTuru
            // 
            cmbHayvanTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbHayvanTuru.FormattingEnabled = true;
            cmbHayvanTuru.Items.AddRange(new object[] { "Köpek", "Ördek" });
            cmbHayvanTuru.Location = new System.Drawing.Point(145, 27);
            cmbHayvanTuru.Name = "cmbHayvanTuru";
            cmbHayvanTuru.Size = new System.Drawing.Size(200, 28);
            cmbHayvanTuru.TabIndex = 1;
            // 
            // lblHayvanAdi
            // 
            lblHayvanAdi.AutoSize = true;
            lblHayvanAdi.Location = new System.Drawing.Point(30, 72);
            lblHayvanAdi.Name = "lblHayvanAdi";
            lblHayvanAdi.Size = new System.Drawing.Size(89, 20);
            lblHayvanAdi.TabIndex = 2;
            lblHayvanAdi.Text = "Hayvan Adı:";
            // 
            // txtHayvanAdi
            // 
            txtHayvanAdi.Location = new System.Drawing.Point(145, 69);
            txtHayvanAdi.Name = "txtHayvanAdi";
            txtHayvanAdi.Size = new System.Drawing.Size(200, 27);
            txtHayvanAdi.TabIndex = 3;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new System.Drawing.Point(145, 110);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(200, 36);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Sisteme Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // lstHayvanlar
            // 
            lstHayvanlar.FormattingEnabled = true;
            lstHayvanlar.ItemHeight = 20;
            lstHayvanlar.Location = new System.Drawing.Point(30, 165);
            lstHayvanlar.Name = "lstHayvanlar";
            lstHayvanlar.Size = new System.Drawing.Size(315, 144);
            lstHayvanlar.TabIndex = 5;
            // 
            // btnSesCikar
            // 
            btnSesCikar.Location = new System.Drawing.Point(30, 325);
            btnSesCikar.Name = "btnSesCikar";
            btnSesCikar.Size = new System.Drawing.Size(315, 38);
            btnSesCikar.TabIndex = 6;
            btnSesCikar.Text = "Seçili Hayvana Ses Çıkar";
            btnSesCikar.UseVisualStyleBackColor = true;
            btnSesCikar.Click += btnSesCikar_Click;
            // 
            // lblSesSonuc
            // 
            lblSesSonuc.AutoSize = true;
            lblSesSonuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblSesSonuc.Location = new System.Drawing.Point(30, 380);
            lblSesSonuc.Name = "lblSesSonuc";
            lblSesSonuc.Size = new System.Drawing.Size(113, 23);
            lblSesSonuc.TabIndex = 7;
            lblSesSonuc.Text = "Çalınan Ses: -";
            // 
            // Form2
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(380, 430);
            Controls.Add(lblSesSonuc);
            Controls.Add(btnSesCikar);
            Controls.Add(lstHayvanlar);
            Controls.Add(btnKaydet);
            Controls.Add(txtHayvanAdi);
            Controls.Add(lblHayvanAdi);
            Controls.Add(cmbHayvanTuru);
            Controls.Add(lblHayvanTuru);
            Name = "Form2";
            Text = "Hayvan Sesleri Uygulaması";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHayvanTuru;
        private System.Windows.Forms.ComboBox cmbHayvanTuru;
        private System.Windows.Forms.Label lblHayvanAdi;
        private System.Windows.Forms.TextBox txtHayvanAdi;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.ListBox lstHayvanlar;
        private System.Windows.Forms.Button btnSesCikar;
        private System.Windows.Forms.Label lblSesSonuc;
    }
}