using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Villorente_OOPCPE201
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }
        private double total_amount = 0;
        private int total_qty = 0;


        private void Form6_Load(object sender, EventArgs e)
        {

            pictureBox2.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Meat.jpeg");
            pictureBox3.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Peppapizza.jpg");
            pictureBox4.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\VeggiePizza.jpeg");
            pictureBox5.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Hawwainpizza.jpeg");
            pictureBox6.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Ham.jpeg");
            pictureBox7.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\FourChessPizza.jpeg");
            pictureBox8.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Newyork.jpeg");
            pictureBox9.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Mushroompizza.jpeg");
            pictureBox10.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Phillypizza.jpeg");
            pictureBox11.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Deepfriedpizza.jpeg");
            pictureBox12.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Sausagepizza.jpeg");
            pictureBox13.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Silicanpizza.jpeg");
            pictureBox14.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\ChickenAlfredo.jpeg");
            pictureBox15.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\BuffloPizza.jpeg");
            pictureBox16.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\bbqPizza.jpg");
            pictureBox17.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Pestopizza.jpeg");
            pictureBox18.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Neo.jpeg");
            pictureBox19.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\White.jpeg");
            pictureBox20.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Feta.jpeg");
            pictureBox21.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Sqaurepizza.jpeg");
            pricetxtbox.Enabled = false;
            Discounted.Enabled = false;
            Change.Enabled = false;
            Totalbills.Enabled = false;
            Discount.Enabled = false;
            TotalQuantity.Enabled = false;
            AFriedchicken.Enabled = false;
            ALargeFries.Enabled = false;
            ASidedish.Enabled = false;
            Acoke.Enabled = false;
            ASpecialpizzadelights.Enabled = false;
            BHalohalo.Enabled = false;
            BSixChicken.Enabled = false;
            BCarbonara.Enabled = false;
            BFamilyFries.Enabled = false;
            BHawaaianpizza.Enabled = false;
            textBox1.Enabled = false;
        }

        private void FoodBundleABtn_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                double price;
                this.BackColor = Color.FromArgb(255, 255, 128);


                Displaypicture.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Ya.jpeg");

                AFriedchicken.Enabled = true;
                Acoke.Enabled = true;
                ASidedish.Enabled = true;
                ASpecialpizzadelights.Enabled = true;
                ALargeFries.Enabled = true;
                BCarbonara.Enabled = false;
                BFamilyFries.Enabled = false;
                BHawaaianpizza.Enabled = false;
                BHalohalo.Enabled = false;
                BSixChicken.Enabled = false;
                pricetxtbox.Text = "1,000.00";
                Discount.Text = "200.00";
                displaylistbox.Items.Add(FoodBundleABtn.Text + "          " + pricetxtbox.Text);
                displaylistbox.Items.Add("          Discount Amount: " + "         " + Discount.Text);
                Quantity.Text = "0";
                Quantity.Focus();




            }
            catch (Exception)
            {
                MessageBox.Show("Invalid date input in quantity");
                Quantity.Clear();
                Quantity.Focus();
            }
        }

        private void FoodBundleBBtn_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                this.BackColor = Color.FromArgb(155, 155, 128);

                Displaypicture.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\b2.jpeg");
                AFriedchicken.Enabled = false;
                Acoke.Enabled = false;
                ASidedish.Enabled = false;
                ASpecialpizzadelights.Enabled = false;
                ALargeFries.Enabled = false;
                BCarbonara.Enabled = true;
                BFamilyFries.Enabled = true;
                BHawaaianpizza.Enabled = true;
                BHalohalo.Enabled = true;
                BSixChicken.Enabled = true;
                pricetxtbox.Text = "1,299.00";
                Discount.Text = "194.85";
                displaylistbox.Items.Add(FoodBundleBBtn.Text + "          " + pricetxtbox.Text);
                displaylistbox.Items.Add("          Discount Amount: " + "         " + Discount.Text);
                Quantity.Text = "0";
                Quantity.Focus();


            }
            catch (Exception)
            {
                MessageBox.Show("Invalid date input in quantity");
                Quantity.Clear();
                Quantity.Focus();
            }
        }

        private void CalculateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                double cash_given, change, total_amountPaid;
                cash_given = Convert.ToDouble(Cashgiven.Text);
                total_amountPaid = Convert.ToDouble(Totalbills.Text);
                change = cash_given - total_amountPaid;

                Change.Text = change.ToString("n");
                displaylistbox.Items.Add("Total Bills: " + "          " + Totalbills.Text);
                displaylistbox.Items.Add("Cash Given: " + "          " + Cashgiven.Text);
                displaylistbox.Items.Add("Change: " + "          " + Change.Text);
                displaylistbox.Items.Add("Total No. of Items: " + "          " + TotalQuantity.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Invalid date input in quantity");
                Quantity.Clear();
                Quantity.Focus();
            }
        }

        private void PrintBtn_Click(object sender, EventArgs e)
        {
            Lesson23 print = new Lesson23();
            foreach (object item in this.displaylistbox.Items)
            {
                print.Display123.Items.Add(item.ToString());
            }
            print.Show();
        }

        private void RemoveBtn_Click(object sender, EventArgs e)
        {
            if (displaylistbox.SelectedIndex != -1)
            {

                displaylistbox.Items.RemoveAt(displaylistbox.SelectedIndex);
            }
        }

        private void NewBtn_Click(object sender, EventArgs e)
        {
            FoodBundleABtn.Checked = false;
            FoodBundleBBtn.Checked = false;
            Displaypicture.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\wawa.png");
            AFriedchicken.Enabled = false;
            ALargeFries.Enabled = false;
            ASidedish.Enabled = false;
            Acoke.Enabled = false;
            ASpecialpizzadelights.Enabled = false;
            BHalohalo.Enabled = false;
            BSixChicken.Enabled = false;
            BCarbonara.Enabled = false;
            BFamilyFries.Enabled = false;
            BHawaaianpizza.Enabled = false;
            pricetxtbox.Clear();
            Quantity.Clear();
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
            checkBox7.Checked = false;
            checkBox8.Checked = false;
            checkBox9.Checked = false;
            checkBox10.Checked = false;
            checkBox11.Checked = false;
            checkBox12.Checked = false;
            checkBox13.Checked = false;
            checkBox14.Checked = false;
            checkBox15.Checked = false;
            checkBox16.Checked = false;
            checkBox17.Checked = false;
            checkBox18.Checked = false;
            checkBox19.Checked = false;
            checkBox20.Checked = false;
            displaylistbox.Items.Clear();
            total_amount = 0;
            total_qty = 0;
            Totalbills.Text = "0.00";
            TotalQuantity.Text = "0";
            Discount.Text = "0.00";

        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Quantity_TextChanged(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(pricetxtbox.Text) || string.IsNullOrEmpty(Quantity.Text) || string.IsNullOrEmpty(Discount.Text))
            {
                return;
            }

            double price, discounted_amount, discount_amount;
            int qty;
            price = Convert.ToDouble(pricetxtbox.Text);
            qty = Convert.ToInt32(Quantity.Text);
            discount_amount = Convert.ToDouble(Discount.Text);
            discounted_amount = (price - discount_amount) * qty;
            total_qty += qty;
            TotalQuantity.Text = total_qty.ToString();
            total_amount += discounted_amount;
            Totalbills.Text = total_amount.ToString("n");
            Discounted.Text = discounted_amount.ToString("n");


        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {


            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "230.00";
            displaylistbox.Items.Add(checkBox1.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "270.00";
            displaylistbox.Items.Add(checkBox2.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "230.00";
            displaylistbox.Items.Add(checkBox3.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "370.00";
            displaylistbox.Items.Add(checkBox4.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "394.00";
            displaylistbox.Items.Add(checkBox5.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "324.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox6.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "344.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox7.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "231.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox8.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "394.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox9.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox10_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "310.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox10.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox11_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "257.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox11.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox12_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "475.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox12.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox13_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "341.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox13.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox14_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "348.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox14.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox15_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "334.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox15.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox17_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "354.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox17.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox16_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "324.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox16.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox18_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "338.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox18.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox19_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "234.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox19.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void checkBox20_CheckedChanged(object sender, EventArgs e)
        {
            double price;
            Discount.Text = "0.00";
            pricetxtbox.Text = "341.00";
            price = Convert.ToDouble(pricetxtbox.Text);
            displaylistbox.Items.Add(checkBox20.Text + "          " + pricetxtbox.Text);
            Quantity.Text = "0";
            Quantity.Focus();
        }

        private void displaylistbox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
