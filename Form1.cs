namespace Villorente_OOPCPE201
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "breakfast Meal b";
            priceTxtbox.Text = "369";
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Solo food A";
            priceTxtbox.Text = "329";
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Dessert";
            priceTxtbox.Text = "102";
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Fiesta";
            priceTxtbox.Text = "247";
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "classix";
            priceTxtbox.Text = "160";
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Breakfast";
            priceTxtbox.Text = "156";
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "grilled";
            priceTxtbox.Text = "450";
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Family";
            priceTxtbox.Text = "359";
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Family 2";
            priceTxtbox.Text = "700";
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Solo food C";
            priceTxtbox.Text = "172";
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Friend";
            priceTxtbox.Text = "186";
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Famoly 3";
            priceTxtbox.Text = "309";
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Coke";
            priceTxtbox.Text = "150";
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Ice tea";
            priceTxtbox.Text = "107";
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Rice";
            priceTxtbox.Text = "20";
        }

        private void newBtn_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Clear();
            priceTxtbox.Clear();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form2 ob = new Form2();
            ob.Show();
        }
    }
}
