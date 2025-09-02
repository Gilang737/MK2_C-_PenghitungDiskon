using System.Globalization;

namespace Diskon
{
    public partial class Form1 : Form
    {
        private int total = 0;
        public Form1()
        {
            InitializeComponent();
        }

        public void Bayar()
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void txt_setelahdiskon_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int hrgasli = 0, dskn = 0, besardiskon = 0;

            string hargaText = txt_harga.Text.Replace(".", "");
            string diskonText = txt_diskon.Text.Replace(".", "");

            int.TryParse(hargaText, out hrgasli);
            int.TryParse(diskonText, out dskn);

            total = hrgasli - (hrgasli * dskn / 100);
            besardiskon = hrgasli - total;

            txt_nilaidiskon.Text = besardiskon.ToString("N0", new CultureInfo("id-ID"));
            txt_setelahdiskon.Text = total.ToString("N0", new CultureInfo("id-ID"));
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.KeyDown += new KeyEventHandler(Form1_KeyDown);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txt_diskon.Focused)
            {
                btn_diskon.PerformClick();
                e.Handled = true;
                txt_bayar.Focus();
            }

            else if (e.KeyCode == Keys.Enter && txt_bayar.Focused)
            {
                btn_kembali.PerformClick();
                e.Handled = true;
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            int kembali, byr = 0;

            string bayarText = txt_bayar.Text.Replace(".", "");

            int.TryParse(bayarText, out byr);

            kembali = byr - total;

            txt_kembali.Text = kembali.ToString("N0", new CultureInfo("id-ID"));
        }

        private void txt_harga_TextChanged(object sender, EventArgs e)
        {
            int cursorPosition = txt_harga.SelectionStart;

            txt_harga.TextChanged -= txt_harga_TextChanged;

            string input = new string(txt_harga.Text.Where(char.IsDigit).ToArray());

            if (long.TryParse(input, out long number))
            {
                txt_harga.Text = number.ToString("N0", new System.Globalization.CultureInfo("id-ID"));

                txt_harga.SelectionStart = txt_harga.Text.Length;
            }

            txt_harga.TextChanged += txt_harga_TextChanged;
        }

        private void txt_bayar_TextChanged(object sender, EventArgs e)
        {
            int cursorPosition = txt_bayar.SelectionStart;

            txt_bayar.TextChanged -= txt_bayar_TextChanged;

            string input = new string(txt_bayar.Text.Where(char.IsDigit).ToArray());

            if (long.TryParse(input, out long number))
            {
                txt_bayar.Text = number.ToString("N0", new System.Globalization.CultureInfo("id-ID"));

                txt_bayar.SelectionStart = txt_bayar.Text.Length;
            }

            txt_bayar.TextChanged += txt_bayar_TextChanged;
        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void txt_nilaidiskon_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            txt_harga.Text = "";
            txt_diskon.Text = "";
            txt_nilaidiskon.Text = "";
            txt_setelahdiskon.Text = "";
            txt_bayar.Text = "";
            txt_kembali.Text = "";

            txt_harga.Focus();
        }
    }
}
