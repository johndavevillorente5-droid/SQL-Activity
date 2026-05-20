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
    public partial class Form12 : Form
    {
        private double basic_netincome = 0.00,
                       basic_numhrs = 0.00,
                       basic_rate = 0.00,
                       hono_netincome = 0.00,
                       hono_numhrs = 0.00,
                       hono_rate = 0.00,
                       other_netincome = 0.00,
                       other_numhrs = 0.00,
                       other_rate = 0.00,
                       grossincome = 0.00,
                       tax = 0;
        private double sss_contrib, pagibig_contrib, philhealth_contrib,
                       total_deduction, net_income;


        public Form12()
        {
            InitializeComponent();
        }

        private void Form12_Load(object sender, EventArgs e)
        {

        }

        private void Basic_Nohours_cutoff_TextChanged(object sender, EventArgs e)
        {
            try
            {
                basic_numhrs = Convert.ToDouble(Basic_Nohours_cutoff.Text);
                basic_rate = Convert.ToDouble(Basic_Rate_hour.Text);
                basic_netincome = basic_numhrs * basic_rate;
                Basic_Total_Income_Cutoff.Text = basic_netincome.ToString("n");

                grossincome = basic_netincome + hono_netincome + other_netincome;
                Gross_Income.Text = grossincome.ToString("n");
            }
            catch (Exception)
            {
                MessageBox.Show("Error occurs in this area. Please contact your administrator!");
            }
        }

        private void Honararium_Nohours_cutoff_TextChanged(object sender, EventArgs e)
        {
            try
            {
                hono_numhrs = Convert.ToDouble(Honararium_Nohours_cutoff.Text);
                hono_rate = Convert.ToDouble(Honararium_Rate_Hour.Text);
                hono_netincome = hono_numhrs * hono_rate;
                Honararium_Total_Income_Cutoff.Text = hono_netincome.ToString("n");

                grossincome = basic_netincome + hono_netincome + other_netincome;
                Gross_Income.Text = grossincome.ToString("n");
            }
            catch (Exception)
            {
                MessageBox.Show("Error occurs in this area. Please contact your administrator!");
            }
        }

        private void Others_Nohours_cutoff_TextChanged(object sender, EventArgs e)
        {
            try
            {
                other_numhrs = Convert.ToDouble(Others_Nohours_cutoff.Text);
                other_rate = Convert.ToDouble(OtherIncome_Rate_Hour.Text);
                other_netincome = other_numhrs * other_rate;
                Other_Total_Income_Cutoff.Text = other_netincome.ToString("n");

                grossincome = basic_netincome + hono_netincome + other_netincome;
                Gross_Income.Text = grossincome.ToString("n");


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
                        if (grossincome >= x && grossincome < x + 1000 || grossincome > x + 1000)
                        {
                            philhealth_value = philhealth_employshare;
                        }
                        philhealth_employshare += 13.75;
                    }
                }
                Philhealth_Contribution.Text = philhealth_value.ToString("n");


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
                        if (grossincome >= x && grossincome < x + 500 || grossincome > x + 500)
                        {
                            sss_value = sss_employshare;
                        }
                        sss_employshare += 18.20;
                    }
                }
                SSS_Contribution.Text = sss_value.ToString("n");


                if (grossincome < (250000 / 24))
                {
                    Tax.Text = "0.00";
                }
                else if (grossincome > 10416.67 && grossincome <= 16666.67)
                {
                    tax = (((grossincome * 24) - 250000) * 0.20) / 24;
                    Tax.Text = tax.ToString("n");
                }
                else if (grossincome > 16666.67 && grossincome <= 33333.33)
                {
                    tax = ((((grossincome * 24) - 400000) * 0.25) + 30000) / 24;
                    Tax.Text = tax.ToString("n");
                }
                else if (grossincome > 33333.33 && grossincome <= 83333.33)
                {
                    tax = ((((grossincome * 24) - 800000) * 0.30) + 130000) / 24;
                    Tax.Text = tax.ToString("n");
                }
                else if (grossincome > 83333.33 && grossincome <= 333333.33)
                {
                    tax = ((((grossincome * 24) - 2000000) * 0.32) + 490000) / 24;
                    Tax.Text = tax.ToString("n");
                }
                else
                {
                    tax = ((((grossincome * 24) - 8000000) * 0.35) + 2410000) / 24;
                    Tax.Text = tax.ToString("n");
                }

                Pagibig_Contribution.Text = "100";
            }
            catch (Exception)
            {
                MessageBox.Show("Errors occurs in this area. Please contact your administrator!");
            }
        }

        private void Calcualte_Click(object sender, EventArgs e)
        {
            try
            {
                sss_contrib = Convert.ToDouble(SSS_Contribution.Text);
                pagibig_contrib = Convert.ToDouble(Pagibig_Contribution.Text);
                philhealth_contrib = Convert.ToDouble(Philhealth_Contribution.Text);
                tax = Convert.ToDouble(Tax.Text);

                total_deduction = sss_contrib + pagibig_contrib + philhealth_contrib + tax;
                net_income = grossincome - total_deduction;

                Netincome.Text = net_income.ToString("C");
                Total_Deductions.Text = total_deduction.ToString("C");
                Gross_Income.Text = grossincome.ToString("C");
            }
            catch (Exception)
            {
                MessageBox.Show("Error occurs in this area. Please contact your administrator!");
            }
        }

        private void Newbtn_Click(object sender, EventArgs e)
        {
            Basic_Rate_hour.Clear();
            Basic_Nohours_cutoff.Clear();
            Basic_Total_Income_Cutoff.Clear();
            Honararium_Rate_Hour.Clear();
            Honararium_Nohours_cutoff.Clear();
            Honararium_Total_Income_Cutoff.Clear();
            OtherIncome_Rate_Hour.Clear();
            Others_Nohours_cutoff.Clear();
            Other_Total_Income_Cutoff.Clear();
            SSS_Contribution.Clear();
            Philhealth_Contribution.Clear();
            Pagibig_Contribution.Clear();
            Total_Deductions.Clear();
            Gross_Income.Clear();
            Netincome.Clear();
            Tax.Clear();
        }

        private void ExitBTrn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Basic_Rate_hour_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
