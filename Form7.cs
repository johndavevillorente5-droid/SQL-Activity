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
    public partial class Form7 : Form
    {
        private double basic_netincome = 0.00, basic_numhrs = 0.00,
          basic_rate = 0.00, hono_netincome = 0.00, hono_numhrs = 0.00,
          hono_rate = 0.00, other_netincome = 0.00, other_numhrs = 0.00,
          other_rate = 0.00;
        private double netincome = 0.00,
            grossincome = 0.00, sss_contribution = 0.00, pagibig_contribution = 0.00, philhealth_contribution = 0.00, tax_contrib = 0.00;
        private double sss_loan = 0.00, pagibig_loan = 0.00, salary_savings = 0.00, faculty_sav_loan = 0.00, other_deduction = 0.00, total_deduction = 0.00, total_contrib = 0.00, total_loan = 0.00, salary_loan = 0.00;
        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            Incomepercutoff.Enabled = false;
            Honoraiumpay.Enabled = false;
            Otherincomepay.Enabled = false;
            Netincome.Enabled = false;
            GrossIncome.Enabled = false;
            TotalDeductions.Enabled = false;
            SSSContribution.Text = "00.00";
            Pagibigcontribution.Text = "00.00";
            PhilHealthContri.Text = "00.00";
            Tax2.Text = "00.00";
            SSSloan.Text = "00.00";
            Pagibigloan.Text = "00.00";
            SSSContribution.Text = "00.00";
            Pagibigloan.Text = "00.00";
            Facultysavingdeposit.Text = "00.00";
            Facultysavingloan.Text = "00.00";
            Salaryloan.Text = "00.00";
            TextboxOther.Text = "00.00";
            comboBoxOther1.Text = "Select Other Deduction";
            comboBoxOther1.Items.Add("Others 1");
            comboBoxOther1.Items.Add("Others 2");
            comboBoxOther1.Items.Add("Others 3");
            comboBoxOther1.Items.Add("Others 4");


        }

        private void Incomepercutoff_TextChanged(object sender, EventArgs e)
        {
            basic_numhrs = Convert.ToDouble(NoCutoff1.Text);
            basic_rate = Convert.ToDouble(Rate1.Text);
            basic_netincome = basic_numhrs * basic_rate;
            Incomepercutoff.Text = basic_netincome.ToString("n");

            grossincome = basic_netincome + hono_netincome + other_netincome;
            GrossIncome.Text = grossincome.ToString("n");
        }

        private void Honoraiumpay_TextChanged(object sender, EventArgs e)
        {
            hono_rate = Convert.ToDouble(Rate2.Text);
            hono_numhrs = Convert.ToDouble(Hourcutoff2.Text);
            hono_netincome = hono_numhrs * hono_rate;
            Honoraiumpay.Text = hono_netincome.ToString("n");
            grossincome = basic_netincome + hono_netincome + other_netincome;
            GrossIncome.Text = grossincome.ToString("n"); 
        }

        private void Otherincomepay_TextChanged(object sender, EventArgs e)
        {
            other_numhrs = Convert.ToDouble(Rate3.Text);
            other_rate = Convert.ToDouble(Hourcutoff3.Text);
            other_netincome = other_numhrs * other_rate;
            Otherincomepay.Text = other_netincome.ToString("n");

            
            grossincome = basic_netincome + hono_netincome + other_netincome;
            GrossIncome.Text = grossincome.ToString("n");
        }

        private void comboBoxOther1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxOther1.Text == "Others 1")
            {
                TextboxOther.Text = "500.00";
            }
            else if (comboBoxOther1.Text == "Others 2")
            {
                TextboxOther.Text = "550.00";
            }
            else if (comboBoxOther1.Text == "Others 3")
            {
                TextboxOther.Text = "1550.00";
            }
            else if (comboBoxOther1.Text == "Others 4")
            {
                TextboxOther.Text = "1250.00";
            }
            else
            {
                MessageBox.Show("No other loan option selected.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Activity24 print1 = new Activity24();
            print1.Display123.Items.AddRange(this.Displaylistbox.Items);
            print1.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                Displaylistbox.Items.Add("Employee Number: " + Employeenumber.Text);
                Displaylistbox.Items.Add("First Name: " + Firstname.Text);
                Displaylistbox.Items.Add("Middle Name: " + MiddleName.Text);
                Displaylistbox.Items.Add("Surame: " + Surname.Text);
                Displaylistbox.Items.Add("Designation: " + Designation.Text);
                Displaylistbox.Items.Add("Employee Status: " + Employeestatus.Text);
                Displaylistbox.Items.Add("Department: " + Department.Text);
                Displaylistbox.Items.Add("Pay Date: " + Paydate.Text);
                Displaylistbox.Items.Add("---------------------------------------------------------------------");
                Displaylistbox.Items.Add("Basic Pay No. of Hours" + NoCutoff1.Text);
                Displaylistbox.Items.Add("Basic Pay Rate per Hour: " + Rate1.Text);
                Displaylistbox.Items.Add("Basic Pay Income: " + Incomepercutoff.Text);
                Displaylistbox.Items.Add("---------------------------------------------------------------------");
                Displaylistbox.Items.Add("Honorarium Pay No. of Hours: " + Rate2.Text);
                Displaylistbox.Items.Add("Honorarium Pay Rate per Hour: " + Hourcutoff2.Text);
                Displaylistbox.Items.Add("Honorarium Pay Income: " + Honoraiumpay.Text);
                Displaylistbox.Items.Add("---------------------------------------------------------------------");
                Displaylistbox.Items.Add("Other Income Pay No. of Hours: " + Rate3.Text);
                Displaylistbox.Items.Add("Other Income Pay Rate per Hour: " + Hourcutoff3.Text);
                Displaylistbox.Items.Add("Other Income: " + Otherincomepay.Text);
                Displaylistbox.Items.Add("---------------------------------------------------------------------");
                Displaylistbox.Items.Add("SSS Contribution: " + SSSContribution);
                Displaylistbox.Items.Add("Pag-IBIG Contribution: " + Pagibigcontribution.Text);
                Displaylistbox.Items.Add("PhilHealth Contribution: " + PhilHealthContri);
                Displaylistbox.Items.Add("Tax Contribution: " + Tax2.Text);
                Displaylistbox.Items.Add("SSS Loan: " + SSSloan.Text);
                Displaylistbox.Items.Add("Pag-IBIG Loan: " + Pagibigloan.Text);
                Displaylistbox.Items.Add("Faculty Savings Deposit: " + Facultysavingdeposit.Text);
                Displaylistbox.Items.Add("Faculty Savings Loan: " + Facultysavingloan.Text);
                Displaylistbox.Items.Add("Salary Loan: " + Salaryloan.Text);
                Displaylistbox.Items.Add("Other Loan: " + TextboxOther.Text);
                Displaylistbox.Items.Add("---------------------------------------------------------------------");
                Displaylistbox.Items.Add("Total Deduction: " + TotalDeductions.Text);
                Displaylistbox.Items.Add("Gross Income: " + GrossIncome.Text);
                Displaylistbox.Items.Add("Net Income: " + Netincome.Text);
                Displaylistbox.Items.Add("---------------------------------------------------------------------");

            }
            catch (Exception)
            {
                MessageBox.Show("Error");

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try

            {

                sss_contribution = Convert.ToDouble(SSSContribution.Text);

                pagibig_contribution = Convert.ToDouble(Pagibigcontribution.Text);

                philhealth_contribution = Convert.ToDouble(PhilHealthContri.Text);

                tax_contrib = Convert.ToDouble(Tax2.Text);

                sss_loan = Convert.ToDouble(SSSloan.Text);

                pagibig_loan = Convert.ToDouble(Pagibigloan.Text);

                salary_loan = Convert.ToDouble(Salaryloan.Text);

                faculty_sav_loan = Convert.ToDouble(Facultysavingloan.Text);

                salary_savings = Convert.ToDouble(Facultysavingdeposit.Text);

                other_deduction = Convert.ToDouble(TextboxOther.Text);

                total_contrib = sss_contribution + pagibig_loan + pagibig_contribution + philhealth_contribution + tax_contrib;

                total_loan = sss_loan + pagibig_loan + salary_loan + faculty_sav_loan + salary_savings + other_deduction;

                total_deduction = total_contrib + total_loan;

                TotalDeductions.Text = total_deduction.ToString("n");

                netincome = grossincome - total_deduction;

                Netincome.Text = netincome.ToString("n");

                grossincome = basic_netincome + hono_netincome + other_netincome;

                GrossIncome.Text = grossincome.ToString("n");

            }

            catch (Exception)
            {

                MessageBox.Show("Invalid Value Please Re enter the value again");



            }
        }



        private void button3_Click(object sender, EventArgs e)
        {
            Employeenumber.Clear();
            Firstname.Clear();
            MiddleName.Clear();
            Surname.Clear();
            CivilStatus.Clear();
            Designation.Clear();
            Numberdep.Clear();
            Employeestatus.Clear();
            Department.Clear();
            Netincome.Clear();
            Rate1.Clear();
            NoCutoff1.Clear();
            Incomepercutoff.Clear();
            Rate2.Clear();
            Hourcutoff2.Clear();
            Honoraiumpay.Clear();
            Rate3.Clear();
            Hourcutoff3.Clear();
            Otherincomepay.Clear();
            Netincome.Clear();
            GrossIncome.Clear();
            SSSContribution.Clear();
            Pagibigcontribution.Clear();
            PhilHealthContri.Clear();
            Tax2.Clear();
            SSSloan.Clear();
            Pagibigloan.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Employeenumber.Clear();
            Firstname.Clear();
            MiddleName.Clear();
            Surname.Clear();
            CivilStatus.Clear();
            Designation.Clear();
            Numberdep.Clear();
            Employeestatus.Clear();
            Department.Clear();
            Netincome.Clear();
            Rate1.Clear();
            NoCutoff1.Clear();
            Incomepercutoff.Clear();
            Rate2.Clear();
            Hourcutoff2.Clear();
            Honoraiumpay.Clear();
            Rate3.Clear();
            Hourcutoff3.Clear();
            Otherincomepay.Clear();
            Netincome.Clear();
            GrossIncome.Clear();
            SSSContribution.Clear();
            Pagibigcontribution.Clear();
            PhilHealthContri.Clear();
            Tax2.Clear();
            SSSloan.Clear();
            Pagibigloan.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.gif; *.bmp)| *.jpg; *.jpeg; *.png; *.gif; *.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Displaylistbox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void NoCutoff1_TextChanged(object sender, EventArgs e)
        {

            basic_numhrs = Convert.ToDouble(NoCutoff1.Text);
            basic_rate = Convert.ToDouble(Rate1.Text);
            basic_netincome = basic_numhrs * basic_rate;
            Incomepercutoff.Text = basic_netincome.ToString("n");
            grossincome = basic_netincome + hono_netincome + other_netincome;
            GrossIncome.Text = grossincome.ToString("n");
        }

        private void Hourcutoff3_TextChanged(object sender, EventArgs e)
        {
            try
            {
                
                other_numhrs = Convert.ToDouble(Rate3.Text);
                other_rate = Convert.ToDouble(Hourcutoff3.Text);
                other_netincome = other_numhrs * other_rate;
                Otherincomepay.Text = other_netincome.ToString("n");

                
                grossincome = basic_netincome + hono_netincome + other_netincome;
                GrossIncome.Text = grossincome.ToString("n");

                
                double philhealth_value = 0;
                if (grossincome < 10000)
                {
                    philhealth_value = 137.50;
                }
                else
                {
                    double philhealth_employshare = 137.50;
                    
                    for (int x = 10000; x <= 40000; x += 1000)
                    {
                        if (grossincome >= x && grossincome < x + 1000 || grossincome > 40000)
                        {
                            philhealth_value = philhealth_employshare;
                        }
                        philhealth_employshare += 13.75;
                    }
                }
                PhilHealthContri.Text = philhealth_value.ToString("n");
                philhealth_contribution = philhealth_value;

                double sss_value = 0;
                if (grossincome <= 1000)
                {
                    sss_value = 36.30;
                }
                else
                {
                    double sss_employshare = 36.30;
                   
                    for (int x = 1000; x <= 15750; x += 500)
                    {
                        if (grossincome >= x && grossincome < x + 500 || grossincome > 15750)
                        {
                            sss_value = sss_employshare;
                        }
                        sss_employshare += 18.20;
                    }
                }
                SSSContribution.Text = sss_value.ToString("n");
                sss_contribution = sss_value;      
                if (grossincome < (250000 / 24))
                {
                    Tax2.Text = "0.00";
                    tax_contrib = 0;
                }
                else if (grossincome > 10416.67 && grossincome <= 16666.67)
                {
                    tax_contrib = (((grossincome * 24) - 250000) * 0.20) / 24;
                    Tax2.Text = tax_contrib.ToString("n");
                }
                else if (grossincome > 16666.67 && grossincome <= 33333.33)
                {
                    tax_contrib = ((((grossincome * 24) - 400000) * 0.25) + 30000) / 24;
                    Tax2.Text = tax_contrib.ToString("n");
                }
                else if (grossincome > 33333.33 && grossincome <= 83333.33)
                {
                    tax_contrib = ((((grossincome * 24) - 800000) * 0.30) + 130000) / 24;
                    Tax2.Text = tax_contrib.ToString("n");
                }
                else
                {
                    tax_contrib = ((((grossincome * 24) - 2000000) * 0.32) + 490000) / 24;
                    Tax2.Text = tax_contrib.ToString("n");
                }

              
                Pagibigcontribution.Text = "100.00";
                pagibig_contribution = 100.00;
            }
            catch (Exception)
            {
                MessageBox.Show("Error occurs in this area. Please contact your administrator!");
            }
        }
    }
}
