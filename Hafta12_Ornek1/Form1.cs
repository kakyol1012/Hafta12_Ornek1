namespace Hafta12_Ornek1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool kayitKontrol()
        {
            for (int i = 0; i < listBox1.Items.Count; ++i)
                if (listBox1.Items[i].ToString() == txtNumara.Text)
                    return false;
            return true;
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (kayitKontrol())
            {

                listBox1.Items.Add(txtNumara.Text);
                listBox5.Items.Add(txtAd.Text);
                listBox6.Items.Add(txtSoyad.Text);
                listBox7.Items.Add(cmbSehir.SelectedItem.ToString());
                tabControl1.SelectedIndex = 3;

            }
            else
                label10.Visible = true;


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbSehir.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        private void numaralariGetir()
        {

            comboBox3.Items.Clear();
            foreach (string numara in listBox1.Items)
                comboBox3.Items.Add(numara);

            if (comboBox3.Items.Count > 0)
                comboBox3.SelectedIndex = 0;
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            numaralariGetir();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            string silNo = comboBox3.SelectedItem.ToString();
            int silID = 0;
            foreach (string numara in listBox1.Items)
            {

                if (numara == silNo)
                    break;

                silID += 1;
            }
            listBox1.Items.RemoveAt(silID);
            listBox5.Items.RemoveAt(silID);
            listBox6.Items.RemoveAt(silID);
            listBox7.Items.RemoveAt(silID);

            tabControl1.SelectedIndex = 3;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void txtNumara_TextChanged(object sender, EventArgs e)
        {
            label10.Visible = false;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            numaralariGetir();
            if (listBox1.Items.Count > 0)
                button1.Enabled = true;
            else
                button1.Enabled = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox5.Items[0] = "MEHMET";
        }
    }
}
