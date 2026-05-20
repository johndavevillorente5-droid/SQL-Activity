    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;

    namespace Villorente_OOPCPE201
    {
        public partial class Form2 : Form
        {
            private double total_amount = 0;
            private double discount_total = 0;
            private double discounted_total = 0;
            private int total_qty = 0;
            public Form2()
            {
                InitializeComponent();
            }

            private void Form2_Load(object sender, EventArgs e)
            {
                itemnametxtbox.Enabled = true;
                quantitytxtbox.Enabled = true;
                pricetextbox.Enabled = true;
                discounttxtbox.Enabled = false;
                discountedtxtbox.Enabled = true;
                qty_totaltxtbox.Enabled = true;
                discount_totaltxtbox.Enabled = true;
                discounted_totaltxtbox.Enabled = true;
                changetxtbox.Enabled = false;
                cashrenderedtxtbox.Enabled = true;
                quantitytxtbox.Text = "";
                quantitytxtbox.ReadOnly = false;

                pictureBox1.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\images.jpg");
                pictureBox2.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Classic.jpg");
                pictureBox3.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Dessert.jpg");
                pictureBox4.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Solo.jpg");
                pictureBox5.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\mang-inasal-ready-to-cook-01-2.jpg");
                pictureBox6.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Sisig.jpg");
                pictureBox7.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\bbq.jpg");
                pictureBox8.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Spicy.jpg");
                pictureBox9.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\FIesta.jpg");
                pictureBox20.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Pair.jpg");
                pictureBox16.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Pork.jpg");
                pictureBox12.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Food.jpg");
                pictureBox13.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Size.jpg");
                pictureBox14.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Coke.jpg");
                pictureBox15.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\ice tea.jpg");
                pictureBox10.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Grilled.jpg");
                pictureBox17.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Sauce.jpg");
                pictureBox18.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Pecho.jpg");
                pictureBox11.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Soup.jpg");
                pictureBox19.Image = Image.FromFile("C:\\Users\\John Dave\\Downloads\\SQL ACITIVITY\\Liempo.jpg");

                name15lbl.Text = "Buddy";
                name16lbl.Text = "Solo Meal";
                name17lbl.Text = "Dessert";
                name18lbl.Text = "Solo";
                name19lbl.Text = "Classic";
                name20lbl.Text = "Solo meal 2";
                name21lbl.Text = "bbq";
                name22lbl.Text = "Spicy";
                name23lbl.Text = "Family Meal";
                name24lbl.Text = "Pork";
                name25lbl.Text = "Dessert 2";
                name26lbl.Text = "Breakfast";
                name27lbl.Text = "Family 4";
                name28lbl.Text = "Drink 1";
                name29lbl.Text = "Drink 2";
                name30lbl.Text = "Grilled";
                name31lbl.Text = "Sauce";
                name32lbl.Text = "Family 5";
                name33lbl.Text = "Soup";
                name34lbl.Text = "Liempo";
            }

            private void radioButton1_CheckedChanged(object sender, EventArgs e)
            {
                try
                {
                    int qty;
                    double price, discount_amt, discounted_amt;

                    qty = Convert.ToInt32(quantitytxtbox.Text);
                    price = Convert.ToDouble(pricetextbox.Text);

                    discount_amt = (qty * price) * 0.30;
                    discounted_amt = (qty * price) - discount_amt;

                    discounttxtbox.Text = discount_amt.ToString("n");
                    discountedtxtbox.Text = discounted_amt.ToString("n");

                    regularRbtn.Checked = false;
                    EmployeeRdbtn.Checked = false;
                    noTaxRdbtn.Checked = false;

                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid Data");
                    quantitytxtbox.Clear();
                    quantitytxtbox.Focus();
                }
            }
                

            private void radioButton2_CheckedChanged(object sender, EventArgs e)
            { try
            {
                int qty;
                double price, discount_amt, discounted_amt;

                qty = Convert.ToInt32(quantitytxtbox.Text);
                price = Convert.ToDouble(pricetextbox.Text);

                discount_amt = (qty * price) * 0.10;
                discounted_amt = (qty * price) - discount_amt;

                discounttxtbox.Text = discount_amt.ToString("n");
                discountedtxtbox.Text = discounted_amt.ToString("n");

                radioButton1.Checked = false;
                EmployeeRdbtn.Checked = false;
                noTaxRdbtn.Checked = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Input is Invalid");
                quantitytxtbox.Clear();
                quantitytxtbox.Focus();
            }
            }
            private void radioButton3_CheckedChanged(object sender, EventArgs e)
            {
                try
                {
                    int qty;
                    double price, discount_amt, discounted_amt;

                    qty = Convert.ToInt32(quantitytxtbox.Text);
                    price = Convert.ToDouble(pricetextbox.Text);

                    discount_amt = (qty * price) * 0.15;
                    discounted_amt = (qty * price) - discount_amt;

                    discounttxtbox.Text = discount_amt.ToString("n");
                    discountedtxtbox.Text = discounted_amt.ToString("n");

                    radioButton1.Checked = false;
                    regularRbtn.Checked = false;
                    noTaxRdbtn.Checked = false;
                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid date input in quantity");
                    quantitytxtbox.Clear();
                    quantitytxtbox.Focus();
                }
            }

            private void radioButton4_CheckedChanged(object sender, EventArgs e)
            {
                try
                {
                int qty;
                double price, discount_amt, discounted_amt;

                qty = Convert.ToInt32(quantitytxtbox.Text);
                price = Convert.ToDouble(pricetextbox.Text);

                discount_amt = (qty * price) * 0.10;
                discounted_amt = (qty * price) - discount_amt;

                discounttxtbox.Text = discount_amt.ToString("n");
                discountedtxtbox.Text = discounted_amt.ToString("n");

                radioButton1.Checked = false;
                regularRbtn.Checked = false;
                EmployeeRdbtn.Checked = false;
            }
                catch (Exception)
                {
                    MessageBox.Show("Invalid date input in quantity");
                    quantitytxtbox.Clear();
                    quantitytxtbox.Focus();
                }
            }

            private void button1_Click(object sender, EventArgs e)
            {
                try
                {

                    int qty;
                    double discount_amt, discounted_amt, cash_rendered, change;
                    qty = Convert.ToInt32(quantitytxtbox.Text);
                    discount_amt = Convert.ToDouble(discounttxtbox.Text);
                    discounted_amt = Convert.ToDouble(discountedtxtbox.Text);
                    cash_rendered = Convert.ToDouble(cashrenderedtxtbox.Text);
                    qty_totaltxtbox.Text += qty;
                    discount_totaltxtbox.Text += discount_amt;
                    discounted_totaltxtbox.Text += discounted_amt;
                    change = cash_rendered - discounted_amt;
                    qty_totaltxtbox.Text = qty_totaltxtbox.Text.ToString();
                    discount_totaltxtbox.Text = discount_total.ToString("n");
                    discounted_totaltxtbox.Text = discounted_total.ToString("n");
                    changetxtbox.Text = change.ToString("n");
                    cashrenderedtxtbox.Text = cash_rendered.ToString("n");
                }
                catch
                {
                    MessageBox.Show("Invalid Data");
                }
            }
            private void ExitBtn_Click(object sender, EventArgs e)
            {
                Close();
            }

            private void NewBtn_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Clear();
                quantitytxtbox.Clear();
                discountedtxtbox.Clear();
                discounttxtbox.Clear();
                changetxtbox.Clear();
                cashrenderedtxtbox.Clear();
            }

            private void pictureBox1_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name15lbl.Text;
                pricetextbox.Text = "329";
            }

            private void pictureBox2_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name16lbl.Text;
                pricetextbox.Text = "158";
            }

            private void pictureBox3_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name17lbl.Text;
                pricetextbox.Text = "105";
            }

            private void pictureBox4_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name18lbl.Text;
                pricetextbox.Text = "419";
            }

            private void pictureBox5_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name19lbl.Text;
                pricetextbox.Text = "109";
            }

            private void pictureBox6_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name20lbl.Text;
                pricetextbox.Text = "201";
            }

            private void pictureBox7_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name21lbl.Text;
                pricetextbox.Text = "129";
            }

            private void pictureBox8_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name22lbl.Text;
                pricetextbox.Text = "319";
            }

            private void pictureBox9_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name23lbl.Text;
                pricetextbox.Text = "406";
            }

            private void pictureBox20_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name25lbl.Text;
                pricetextbox.Text = "145";
            }

            private void pictureBox12_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name26lbl.Text;
                pricetextbox.Text = "101";
            }

            private void pictureBox13_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name27lbl.Text;
                pricetextbox.Text = "319";
            }

            private void pictureBox14_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name28lbl.Text;
                pricetextbox.Text = "99";
            }

            private void pictureBox15_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name29lbl.Text;
                pricetextbox.Text = "98";
            }

            private void pictureBox10_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name30lbl.Text;
                pricetextbox.Text = "198";
            }

            private void pictureBox17_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name31lbl.Text;
                pricetextbox.Text = "25";
            }

            private void pictureBox18_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name32lbl.Text;
                pricetextbox.Text = "380";
            }

            private void pictureBox11_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name33lbl.Text;
                pricetextbox.Text = "40";
            }

            private void pictureBox19_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name34lbl.Text;
                pricetextbox.Text = "185";
            }

            private void pictureBox16_Click(object sender, EventArgs e)
            {
                itemnametxtbox.Text = name24lbl.Text;
            }

            private void textBox12_TextChanged(object sender, EventArgs e)
            {

            }

            private void quantitytxtbox_TextChanged(object sender, EventArgs e)
            {

            }
        }
    }
