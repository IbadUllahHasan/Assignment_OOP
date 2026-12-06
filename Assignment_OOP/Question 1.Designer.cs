using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Assignment_OOP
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblAracTuru = new System.Windows.Forms.Label();
            cmbAracTuru = new System.Windows.Forms.ComboBox();
            lblGuzergahNo = new System.Windows.Forms.Label();
            txtGuzergahNo = new System.Windows.Forms.TextBox();
            lblKapasite = new System.Windows.Forms.Label();
            txtKapasite = new System.Windows.Forms.TextBox();
            btnYolcuAl = new System.Windows.Forms.Button();
            btnUcretTahsilEt = new System.Windows.Forms.Button();
            lstIslemler = new System.Windows.Forms.ListBox();
            SuspendLayout();
            // 
            // lblAracTuru
            // 
            lblAracTuru.AutoSize = true;
            lblAracTuru.Location = new System.Drawing.Point(30, 30);
            lblAracTuru.Name = "lblAracTuru";
            lblAracTuru.Size = new System.Drawing.Size(77, 20);
            lblAracTuru.TabIndex = 0;
            lblAracTuru.Text = "Araç Türü:";
            // 
            // cmbAracTuru
            // 
            cmbAracTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbAracTuru.FormattingEnabled = true;
            cmbAracTuru.Items.AddRange(new object[] { "Otobüs", "Metro" });
            cmbAracTuru.Location = new System.Drawing.Point(150, 27);
            cmbAracTuru.Name = "cmbAracTuru";
            cmbAracTuru.Size = new System.Drawing.Size(220, 28);
            cmbAracTuru.TabIndex = 1;
            // 
            // lblGuzergahNo
            // 
            lblGuzergahNo.AutoSize = true;
            lblGuzergahNo.Location = new System.Drawing.Point(30, 72);
            lblGuzergahNo.Name = "lblGuzergahNo";
            lblGuzergahNo.Size = new System.Drawing.Size(96, 20);
            lblGuzergahNo.TabIndex = 2;
            lblGuzergahNo.Text = "Güzergah No:";
            // 
            // txtGuzergahNo
            // 
            txtGuzergahNo.Location = new System.Drawing.Point(150, 69);
            txtGuzergahNo.Name = "txtGuzergahNo";
            txtGuzergahNo.Size = new System.Drawing.Size(220, 27);
            txtGuzergahNo.TabIndex = 3;
            // 
            // lblKapasite
            // 
            lblKapasite.AutoSize = true;
            lblKapasite.Location = new System.Drawing.Point(30, 114);
            lblKapasite.Name = "lblKapasite";
            lblKapasite.Size = new System.Drawing.Size(68, 20);
            lblKapasite.TabIndex = 4;
            lblKapasite.Text = "Kapasite:";
            // 
            // txtKapasite
            // 
            txtKapasite.Location = new System.Drawing.Point(150, 111);
            txtKapasite.Name = "txtKapasite";
            txtKapasite.Size = new System.Drawing.Size(220, 27);
            txtKapasite.TabIndex = 5;
            // 
            // btnYolcuAl
            // 
            btnYolcuAl.Location = new System.Drawing.Point(30, 160);
            btnYolcuAl.Name = "btnYolcuAl";
            btnYolcuAl.Size = new System.Drawing.Size(160, 38);
            btnYolcuAl.TabIndex = 6;
            btnYolcuAl.Text = "Yolcu Al";
            btnYolcuAl.UseVisualStyleBackColor = true;
            btnYolcuAl.Click += btnYolcuAl_Click;
            // 
            // btnUcretTahsilEt
            // 
            btnUcretTahsilEt.Location = new System.Drawing.Point(210, 160);
            btnUcretTahsilEt.Name = "btnUcretTahsilEt";
            btnUcretTahsilEt.Size = new System.Drawing.Size(160, 38);
            btnUcretTahsilEt.TabIndex = 7;
            btnUcretTahsilEt.Text = "Ücret Tahsil Et";
            btnUcretTahsilEt.UseVisualStyleBackColor = true;
            btnUcretTahsilEt.Click += btnUcretTahsilEt_Click;
            // 
            // lstIslemler
            // 
            lstIslemler.FormattingEnabled = true;
            lstIslemler.ItemHeight = 20;
            lstIslemler.Location = new System.Drawing.Point(30, 215);
            lstIslemler.Name = "lstIslemler";
            lstIslemler.Size = new System.Drawing.Size(480, 164);
            lstIslemler.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(540, 410);
            Controls.Add(lstIslemler);
            Controls.Add(btnUcretTahsilEt);
            Controls.Add(btnYolcuAl);
            Controls.Add(txtKapasite);
            Controls.Add(lblKapasite);
            Controls.Add(txtGuzergahNo);
            Controls.Add(lblGuzergahNo);
            Controls.Add(cmbAracTuru);
            Controls.Add(lblAracTuru);
            Name = "Form1";
            Text = "Belediye Toplu Taşıma Sistemi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblAracTuru;
        private System.Windows.Forms.ComboBox cmbAracTuru;
        private System.Windows.Forms.Label lblGuzergahNo;
        private System.Windows.Forms.TextBox txtGuzergahNo;
        private System.Windows.Forms.Label lblKapasite;
        private System.Windows.Forms.TextBox txtKapasite;
        private System.Windows.Forms.Button btnYolcuAl;
        private System.Windows.Forms.Button btnUcretTahsilEt;
        private System.Windows.Forms.ListBox lstIslemler;
    }
}