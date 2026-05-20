using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Villorente_OOPCPE201
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Studentnametxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            Studentnametxtbox.Enabled = true;
            Studentnumbertxtbox.Enabled = true;
        }

        private void BtnBrowser_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();

            openFileDialog1.Title = "Select an Image";
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void Engineering_SelectedIndexChanged(object sender, EventArgs e)
        {



        }

        private void button2_Click(object sender, EventArgs e)
        {
            Studentnametxtbox.Clear();
            Studentnumbertxtbox.Clear();
            textBox4.Clear();
            textBox5.Clear();
            No.Clear();
            CourseCode.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
            textBox12.Clear();
            textBox13.Clear();
            textBox14.Clear();
            textBox15.Clear();
            textBox16.Clear();
            textBox17.Clear();
            textBox18.Clear();
            textBox19.Clear();
            textBox20.Clear();
            textBox21.Clear();
            textBox22.Clear();
            textBox23.Clear();
            textBox24.Clear();
            textBox25.Clear();
            textBox26.Clear();
            textBox27.Clear();
            textBox28.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            listBox4.Items.Clear();
            listBox5.Items.Clear();
            listBox6.Items.Clear();
            listBox7.Items.Clear();
            listBox8.Items.Clear();

            pictureBox1.Image = null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox2.Items.Add(CourseCode.Text);
            listBox3.Items.Add(textBox8.Text);
            listBox4.Items.Add(textBox9.Text);
            listBox5.Items.Add(textBox10.Text);
            listBox6.Items.Add(textBox20.Text);
            listBox7.Items.Add(textBox11.Text);
            listBox8.Items.Add(textBox12.Text);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Computer Engineering");
            comboBox1.Items.Add("Electrical Engineering");
            comboBox1.Items.Add("Mechanical Engineering");
            comboBox1.Items.Add("Civil Engineering");
            comboBox1.Items.Add("Chemical Engineering");
            comboBox1.Items.Add("Industrial Engineering");
            comboBox1.Items.Add("Aeronautical Engineering");
            comboBox1.Items.Add("Software Engineering");

            comboBox1.Refresh();
        }

        private void textBox21_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
