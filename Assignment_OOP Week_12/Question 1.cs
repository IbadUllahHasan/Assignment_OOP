namespace Assignment_OOP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbAracTuru.SelectedIndex = 0;
        }

        private ITasimaAraci AracOlustur()
        {
            string guzergah = txtGuzergahNo.Text;
            int kapasite = Convert.ToInt32(txtKapasite.Text);

            if (cmbAracTuru.SelectedItem.ToString() == "Otobüs")
            {
                return new Otobus(guzergah, kapasite);
            }
            else
            {
                return new Metro(guzergah, kapasite);
            }
        }

        private void btnYolcuAl_Click(object sender, EventArgs e)
        {
            ITasimaAraci arac = AracOlustur();
            lstIslemler.Items.Add(arac.YolcuAl());
        }

        private void btnUcretTahsilEt_Click(object sender, EventArgs e)
        {
            ITasimaAraci arac = AracOlustur();
            lstIslemler.Items.Add(arac.UcretTahsilEt());
        }
    }
}
