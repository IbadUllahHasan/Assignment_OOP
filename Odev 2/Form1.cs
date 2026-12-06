namespace Odev_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textBox6.Enabled = false;
        }

        double subtotal = 0;
        double gunSonuCiro = 0;
        int orderCount = 0;

        private void Hesapla()
        {
            double tax = subtotal * 0.05;
            double tip = 0;

            if (textBox6.Text != "")
            {
                tip = Convert.ToDouble(textBox6.Text);
            }

            double total = subtotal + tax + tip;

            label23.Text = subtotal.ToString("0.00");
            label25.Text = tax.ToString("0.00");
            label26.Text = total.ToString("0.00");
        }

        private void smallcokeminus_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Contains("[Small Coke, 1.00]"))
            {
                listBox1.Items.Remove("[Small Coke, 1.00]");
                subtotal = subtotal - 1.00;
                Hesapla();
            }
        }

        private void smallcokeplus_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("[Small Coke, 1.00]");
            subtotal = subtotal + 1.00;
            Hesapla();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Contains("[Medium Coke, 1.50]"))
            {
                listBox1.Items.Remove("[Medium Coke, 1.50]");
                subtotal = subtotal - 1.50;
                Hesapla();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("[Medium Coke, 1.50]");
            subtotal = subtotal + 1.50;
            Hesapla();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Contains("[Large Coke, 2.00]"))
            {
                listBox1.Items.Remove("[Large Coke, 2.00]");
                subtotal = subtotal - 2.00;
                Hesapla();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("[Large Coke, 2.00]");
            subtotal = subtotal + 2.00;
            Hesapla();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Contains("[Small Latte, 2.00]"))
            {
                listBox1.Items.Remove("[Small Latte, 2.00]");
                subtotal = subtotal - 2.00;
                Hesapla();
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("[Small Latte, 2.00]");
            subtotal = subtotal + 2.00;
            Hesapla();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Contains("[Medium Latte, 2.50]"))
            {
                listBox1.Items.Remove("[Medium Latte, 2.50]");
                subtotal = subtotal - 2.50;
                Hesapla();
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("[Medium Latte, 2.50]");
            subtotal = subtotal + 2.50;
            Hesapla();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Contains("[Large Latte, 3.00]"))
            {
                listBox1.Items.Remove("[Large Latte, 3.00]");
                subtotal = subtotal - 3.00;
                Hesapla();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("[Large Latte, 3.00]");
            subtotal = subtotal + 3.00;
            Hesapla();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Contains("[Small Tea, 1.00]"))
            {
                listBox1.Items.Remove("[Small Tea, 1.00]");
                subtotal = subtotal - 1.00;
                Hesapla();
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("[Small Tea, 1.00]");
            subtotal = subtotal + 1.00;
            Hesapla();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Contains("[Medium Tea, 1.50]"))
            {
                listBox1.Items.Remove("[Medium Tea, 1.50]");
                subtotal = subtotal - 1.50;
                Hesapla();
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("[Medium Tea, 1.50]");
            subtotal = subtotal + 1.50;
            Hesapla();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Contains("[Large Tea, 2.00]"))
            {
                listBox1.Items.Remove("[Large Tea, 2.00]");
                subtotal = subtotal - 2.00;
                Hesapla();
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("[Large Tea, 2.00]");
            subtotal = subtotal + 2.00;
            Hesapla();
        }

        private void button20_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button21_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Masa boş!");
                return;
            }

            string fis = "--- FİŞ ---\n";
            fis = fis + "Masa No: " + textBox2.Text + "\n";
            fis = fis + "Garson: " + textBox3.Text + "\n\n";
            fis = fis + "Siparişler:\n";

            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                fis = fis + listBox1.Items[i].ToString() + "\n";
            }

            fis = fis + "--------------------\n";
            fis = fis + "Toplam Tutar: $" + label26.Text;

            MessageBox.Show(fis, "Fiş Kesildi");

            gunSonuCiro = gunSonuCiro + Convert.ToDouble(label26.Text);

            listBox1.Items.Clear();
            textBox2.Clear();
            textBox6.Clear();
            textBox6.Enabled = false;
            subtotal = 0;
            Hesapla();

            orderCount = orderCount + 1;
            label24.Text = orderCount.ToString();
        }

        private void button22_Click(object sender, EventArgs e)
        {
            MessageBox.Show("İade işlemi tamamlandı.");
        }

        private void button23_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            textBox2.Clear();
            textBox6.Clear();
            textBox6.Enabled = false;
            subtotal = 0;
            Hesapla();
        }

        private void button26_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Kart Provizyonu Başarılı.");
        }

        private void button25_Click(object sender, EventArgs e)
        {
            textBox6.Enabled = true;
            textBox6.Focus();
            Hesapla();
        }

        private void button24_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tamamlanan Sipariş: " + orderCount.ToString() + "\nToplam Gün Sonu Cirosu: $" + gunSonuCiro.ToString("0.00"), "Kasa Raporu");
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            Hesapla();
        }

        
    }
}