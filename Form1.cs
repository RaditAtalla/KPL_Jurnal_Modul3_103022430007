namespace Modul3_103022430007
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double convert(double nilaiAwal, string satuanAwal, string satuanAkhir)
        {
            if (satuanAwal == "Celcius" && satuanAkhir == "Reamur")
            {
                return (4.0 / 5.0) * nilaiAwal;
            } else if (satuanAwal == "Celcius" && satuanAkhir == "Kelvin")
            {
                return nilaiAwal + 273;
            }
            else if (satuanAwal == "Celcius" && satuanAkhir == "Fahrenheit")
            {
                return (9.0 / 5.0) * nilaiAwal + 32;
            }
            else if (satuanAwal == "Reamur" && satuanAkhir == "Kelvin")
            {
                return nilaiAwal * (5.0 / 4.0) + 273;
            }
            else if (satuanAwal == "Reamur" && satuanAkhir == "Fahrenheit")
            {
                return (9.0 / 4.0) * nilaiAwal + 32;
            }
            else if (satuanAwal == "Fahrenheit" && satuanAkhir == "Celcius")
            {
                return (5.0 / 9.0) * (nilaiAwal - 32);
            }
            else if (satuanAwal == "Fahrenheit" && satuanAkhir == "Reamus")
            {
                return (4.0 / 9.0) * (nilaiAwal - 32);
            }
            else if (satuanAwal == "Fahrenheit" && satuanAkhir == "Kelvin")
            {
                return (5.0 / 9.0) * (nilaiAwal - 32) + 273;
            }
            else if (satuanAwal == "Kelvin" && satuanAkhir == "Celcius")
            {
                return (4.0/ 5.0) * (nilaiAwal - 273);
            }
            else if (satuanAwal == "Kelvin" && satuanAkhir == "Reamur")
            {
                return (5.0 / 4.0) * (nilaiAwal - 273);
            }
            else if (satuanAwal == "Kelvin" && satuanAkhir == "Fahrenheit")
            {
                return (9.0 / 5.0) * (nilaiAwal - 273) + 32;
            }
            else
            {
                return 0;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null && comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Pilih satuan terlebih dahulu!");
            }
            else if(textBox1.Text == "")
            {
                MessageBox.Show("Masukkan angka yang valid!");
            }
            else
            {
                double nilaiAkhir = convert(double.Parse(textBox1.Text), comboBox1.SelectedItem.ToString(), comboBox2.SelectedItem.ToString());
                textBox2.Text = nilaiAkhir.ToString();
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
