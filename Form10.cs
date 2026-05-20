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
    public partial class Form10 : Form
    {
        private double basic_netincome = 0.00, basic_numhrs = 0.00,
         basic_rate = 0.00, hono_netincome = 0.00, hono_numhrs = 0.00,
         hono_rate = 0.00, other_netincome = 0.00, other_numhrs = 0.00,
         other_rate = 0.00;
        private double netincome = 0.00,
            grossincome = 0.00, sss_contribution = 0.00, pagibig_contribution = 0.00, philhealth_contribution = 0.00, tax_contrib = 0.00;
        private double sss_loan = 0.00, pagibig_loan = 0.00, salary_savings = 0.00, faculty_sav_loan = 0.00, other_deduction = 0.00, total_deduction = 0.00, total_contrib = 0.00, total_loan = 0.00, salary_loan = 0.00;
        public Form10()
        {
            InitializeComponent();
        }

        private void No_hours_Cutoff1_TextChanged(object sender, EventArgs e)
        {


        }

        private void OtherNo_hours_Cutoff3_TextChanged(object sender, EventArgs e)
        {

        }

        private void GrossIncomeBtn_Click(object sender, EventArgs e)
        {
            try
            {
                double basic_rate = Convert.ToDouble(BasicRate_Hour1.Text);
                double basic_numhrs = Convert.ToDouble(BasicNo_hours_Cutoff1.Text);
                double hono_rate = Convert.ToDouble(HonoraniumRate_Hour2.Text);
                double hono_numhrs = Convert.ToDouble(HonoraniumNo_hours_Cutoff2.Text);
                double other_rate = Convert.ToDouble(OtherRate_Hour3.Text);
                double other_numhrs = Convert.ToDouble(OtherNo_hours_Cutoff3.Text);

                double basic_netincome = basic_rate * basic_numhrs;
                double hono_netincome = hono_rate * hono_numhrs;
                double other_netincome = other_rate * other_numhrs;
                double grossincome = basic_netincome + hono_netincome + other_netincome;
                if (grossincome >= 25750)
                    sss_contribution = 1300.00;
                else if (grossincome >= 25250)
                    sss_contribution = 1275.00;
                else if (grossincome >= 24750)
                    sss_contribution = 1250.00;
                else
                    sss_contribution = 1000.00;
                pagibig_contribution = 200.00;
                philhealth_contribution = grossincome * 0.0125;
                double annual = grossincome * 24;
                double annualTax = 0;

                BasicIncome_Cutoff1.Text = basic_netincome.ToString("N2");
                HonoraniumIncome_Cutoff2.Text = hono_netincome.ToString("N2");
                OtherIncome_Cutoff3.Text = other_netincome.ToString("N2");
                Gross_Income.Text = grossincome.ToString("N2");
                SSS_Contribution.Text = sss_contribution.ToString("N2");
                Philhealth_Contribution.Text = philhealth_contribution.ToString("N2");
                Pagibig_Contribution.Text = pagibig_contribution.ToString("N2");
                Income_Tax_Contribution.Text = tax_contrib.ToString("N2");
            }
            catch (Exception)
            {
                MessageBox.Show("Please input the correct value");
            }
        }

        private void Form10_Load(object sender, EventArgs e)
        {
            BasicIncome_Cutoff1.Enabled = false;
            HonoraniumIncome_Cutoff2.Enabled = false;
            OtherIncome_Cutoff3.Enabled = false;
            Net_Income.Enabled = false;
            Gross_Income.Enabled = false;
            Total_Dedutions.Enabled = false;


        }

        private void BasicIncome_Cutoff1_TextChanged(object sender, EventArgs e)
        {

        }

        private void NetIncomeBtn_Click(object sender, EventArgs e)
        {
            try
            {
                double sss_loan, pagibig_loan, salary_loan, other_deduction;

                
                if (SSS_Loan.Text == "") { sss_loan = 0; }
                else { sss_loan = Convert.ToDouble(SSS_Loan.Text); }

                if (Pagibig_Loan.Text == "") { pagibig_loan = 0; }
                else { pagibig_loan = Convert.ToDouble(Pagibig_Loan.Text); }

                if (Salary_Loan.Text == "") { salary_loan = 0; }
                else { salary_loan = Convert.ToDouble(Salary_Loan.Text); }

                if (Other_Loan.Text == "") { other_deduction = 0; }
                else { other_deduction = Convert.ToDouble(Other_Loan.Text); }

                
                double total_contrib = sss_contribution + philhealth_contribution + pagibig_contribution + tax_contrib;
                double total_loan = sss_loan + pagibig_loan + salary_loan + other_deduction;
                double total_deduction = total_contrib + total_loan;

                
                double netincome = grossincome - total_deduction;

                Total_Dedutions.Text = total_deduction.ToString("N2");
                Net_Income.Text = netincome.ToString("N2");
            }
            catch (Exception)
            {
                MessageBox.Show("Input the Value");
            }

        }

        private void NewBtn_Click(object sender, EventArgs e)
        {
            BasicRate_Hour1.Clear();
            BasicNo_hours_Cutoff1.Clear();
            HonoraniumRate_Hour2.Clear();
            HonoraniumNo_hours_Cutoff2.Clear();
            OtherRate_Hour3.Clear();
            OtherNo_hours_Cutoff3.Clear();
            BasicIncome_Cutoff1.Clear();
            HonoraniumIncome_Cutoff2.Clear();
            OtherIncome_Cutoff3.Clear();
            Gross_Income.Clear(); SSS_Contribution.Clear();
            Philhealth_Contribution.Clear();
            Pagibig_Contribution.Clear();
            Income_Tax_Contribution.Clear();
            SSS_Loan.Clear();
            Pagibig_Loan.Clear();
            Salary_Loan.Clear();
            Other_Loan.Clear();
            Total_Dedutions.Clear();
            Net_Income.Clear();
            FirstName.Clear();
            Middlename.Clear();
            Surname.Clear();
            Civil_Status.Clear();
            Qualified_Dpendents_Status.Clear();
            Employee_Status.Clear();
            Designation.Clear();
            Employee_Number.Clear();
            Department.Clear();
            Faculty_Saving_Deposit.Clear();
            Faculty_Saving_Loan.Clear();

        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {

            Activity24 print1 = new Activity24();
            print1.Display123.Items.AddRange(this.Displaylistbox.Items);
            print1.Show();
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            Displaylistbox.Items.Clear();

            
            Displaylistbox.Items.Add("--- LPU CAVITE PAYROLL UPDATE ---");
            Displaylistbox.Items.Add("Date: " + DateTime.Now.ToString("MM/dd/yyyy"));
            Displaylistbox.Items.Add("---------------------------------------------------------------------");
            Displaylistbox.Items.Add("Employee Number: " + Employee_Number.Text);
            Displaylistbox.Items.Add("Full Name: " + Surname.Text + ", " + FirstName.Text + Middlename.Text);
            Displaylistbox.Items.Add("---------------------------------------------------------------------");
            Displaylistbox.Items.Add("GROSS INCOME: " + Gross_Income.Text);
            Displaylistbox.Items.Add("TOTAL DEDUCTIONS: " + Total_Dedutions.Text);
            Displaylistbox.Items.Add("NET INCOME: " + Net_Income.Text);
            Displaylistbox.Items.Add("---------------------------------------------------------------------");
           

        }
    }
}