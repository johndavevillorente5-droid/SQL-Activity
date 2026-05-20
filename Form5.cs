using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Villorente_OOPCPE201
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        double CompLabFee = 0;
        double SAPFee = 2000;
        double CISCOLabFee = 4500;
        double ExamBookletFee = 450;

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void Clearstudentinformation_Click(object sender, EventArgs e)
        {
            Studentnametxtbox.Clear();
            Studentnumbertxtbox.Clear();
            Programtxtbox.SelectedIndex = -1;
            Yearleveltxtbox.SelectedIndex = -1;
            Scholartxtbox.SelectedIndex = -1;
            Modetxtbox.SelectedIndex = -1;
            ModeofPyament.SelectedIndex = -1;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Coursecode1.Clear();
            Coursecode2.Clear();
            Coursecode3.Clear();
            Coursecode4.Clear();
            Coursecode5.Clear();
            Coursecode6.Clear();
            Coursecode7.Clear();
            Section1.Clear();
            Section2.Clear();
            Section3.Clear();
            Section4.Clear();
            Section5.Clear();
            Section6.Clear();
            Section7.Clear();
            Description1.Clear();
            Description2.Clear();
            Description3.Clear();
            Description4.Clear();
            Description5.Clear();
            Description6.Clear();
            Description7.Clear();
            Labunits1.Clear();
            Labunits2.Clear();
            Labunits3.Clear();
            Labunits4.Clear();
            Labunits5.Clear();
            Labunits6.Clear();
            Labunits7.Clear();
            Labunits1.Clear();
            Labunits2.Clear();
            Labunits3.Clear();
            Labunits4.Clear();
            Labunits5.Clear();
            Labunits6.Clear();
            Labunits7.Clear();
            Credunits1.Clear();
            Credunits2.Clear();
            Credunits3.Clear();
            Credunits4.Clear();
            Credunits5.Clear();
            Credunits6.Clear();
            Credunits7.Clear();
            Time1.Clear();
            Time2.Clear();
            Time3.Clear();
            Time4.Clear();
            Time5.Clear();
            Time6.Clear();
            Time7.Clear();
            Day1.Clear();
            Day2.Clear();
            Day3.Clear();
            Day4.Clear();
            Day5.Clear();
            Day6.Clear();
            Day7.Clear();
            Room1.Clear();
            Room2.Clear();
            Room3.Clear();
            Room4.Clear();
            Room5.Clear();
            Room6.Clear(); Room7.Clear();
            Lecunits1.Clear();
            Lecunits2.Clear();
            Lecunits3.Clear();
            Lecunits4.Clear();
            Lecunits5.Clear();
            Lecunits6.Clear();
            Lecunits7.Clear();


        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            double Totalcredunits = Convert.ToInt32(Lecunits1.Text) + Convert.ToInt32(Lecunits2.Text) + Convert.ToInt32(Lecunits3.Text) + Convert.ToInt32(Lecunits4.Text) + Convert.ToInt32(Lecunits5.Text) + Convert.ToInt32(Lecunits6.Text) + Convert.ToInt32(Lecunits7.Text);
            double totalTuition = Convert.ToInt32(Totalcredunits) * 1500;
            Totaltuition.Text = totalTuition.ToString();

            double Totallabunits = Convert.ToInt32(Labunits1.Text) + Convert.ToInt32(Labunits2.Text) + Convert.ToInt32(Labunits3.Text) + Convert.ToInt32(Labunits4.Text) + Convert.ToInt32(Labunits5.Text) + Convert.ToInt32(Labunits6.Text) + Convert.ToInt32(Labunits7.Text);
            CompLabFee = 2500 * (Totallabunits);
            Comlabfeebox.Text = CompLabFee.ToString();
            double Miscellaneous = CompLabFee + SAPFee + CISCOLabFee + ExamBookletFee;

            Comlabfeebox.Text = Miscellaneous.ToString();
            Sapfee.Text = Miscellaneous.ToString();
            Ciscofee.Text = Miscellaneous.ToString();
            Exambookletfee.Text = Miscellaneous.ToString();

            CompLabFee = Convert.ToInt32(Labunits1.Text) + Convert.ToInt32(Labunits2.Text) + Convert.ToInt32(Labunits3.Text) + Convert.ToInt32(Labunits4.Text) + Convert.ToInt32(Labunits5.Text) + Convert.ToInt32(Labunits6.Text) + Convert.ToInt32(Labunits7.Text) * 2500;
            double Totaltuitionfree = totalTuition + Miscellaneous;
            TotalOthFee.Text = Totaltuitionfree.ToString();

            double Installmentcharge = (Totaltuitionfree - 8000) / 3;
            Firstinstallment.Text = Installmentcharge.ToString();
            Secondinstallment.Text = Installmentcharge.ToString();
            Thirdinstallment.Text = Installmentcharge.ToString();
            if (ModeofPyament.Text == "Installment")
            {
                Downpayment.Text = "8000";
            }
            else
            {
                Downpayment.Text = "";
            }




        }

        private void Form5_Load(object sender, EventArgs e)
        {
            Yearleveltxtbox.Items.Add("1st Year");
            Yearleveltxtbox.Items.Add("2nd Year");
            Yearleveltxtbox.Items.Add("3rd Year");
            Yearleveltxtbox.Items.Add("4th Year");
            Scholartxtbox.Items.Add("Academic Scholar");
            Scholartxtbox.Items.Add("None");
            Programtxtbox.Items.Add("BS Information Technology");
            Programtxtbox.Items.Add("BS Computer Science");
            Programtxtbox.Items.Add("BS Electrical Engineering Systems");
            Programtxtbox.Items.Add("BS Computer Engineering");
            Programtxtbox.Items.Add("BS Mechanical Engineering");
            Programtxtbox.Items.Add("BS Industrial Engineering");
            Modetxtbox.Items.Add("Installment");
            Modetxtbox.Items.Add("8000");
            ModeofPyament.Items.Add("Fullpayment");
            ModeofPyament.Items.Add("Installment");
        }

        private void Lecunits1_TextChanged(object sender, EventArgs e)
        {
            if (Lecunits1.Text != "" && Labunits1.Text != "")
            {
                Credunits1.Text = (Convert.ToInt32(Lecunits1.Text) + Convert.ToInt32(Labunits1.Text)).ToString();
            }
        }

        private void Lecunits2_TextChanged(object sender, EventArgs e)
        {
            if (Lecunits2.Text != "" && Labunits2.Text != "")
            {
                Credunits2.Text = (Convert.ToInt32(Lecunits2.Text) + Convert.ToInt32(Labunits2.Text)).ToString();
            }

        }

        private void Lecunits3_TextChanged(object sender, EventArgs e)
        {
            if (Lecunits3.Text != "" && Labunits3.Text != "")
            {
                Credunits3.Text = (Convert.ToInt32(Lecunits3.Text) + Convert.ToInt32(Labunits3.Text)).ToString();
            }
        }

        private void Lecunits4_TextChanged(object sender, EventArgs e)
        {
            if (Lecunits4.Text != "" && Labunits4.Text != "")
            {
                Credunits4.Text = (Convert.ToInt32(Lecunits4.Text) + Convert.ToInt32(Labunits4.Text)).ToString();
            }
        }

        private void Lecunits5_TextChanged(object sender, EventArgs e)
        {
            if (Lecunits5.Text != "" && Labunits5.Text != "")
            {
                Credunits5.Text = (Convert.ToInt32(Lecunits5.Text) + Convert.ToInt32(Labunits5.Text)).ToString();
            }
        }

        private void Lecunits6_TextChanged(object sender, EventArgs e)
        {
            if (Lecunits6.Text != "" && Labunits6.Text != "")
            {
                Credunits6.Text = (Convert.ToInt32(Lecunits6.Text) + Convert.ToInt32(Labunits6.Text)).ToString();
            }
        }

        private void Lecunits7_TextChanged(object sender, EventArgs e)
        {
            if (Lecunits7.Text != "" && Labunits7.Text != "")
            {
                Credunits7.Text = (Convert.ToInt32(Lecunits7.Text) + Convert.ToInt32(Labunits7.Text)).ToString();
            }
        }

        private void Credunits3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Totalcredunits_TextChanged(object sender, EventArgs e)
        {
            Totalcredunits.Text = (Convert.ToInt32(Credunits1.Text) + Convert.ToInt32(Credunits2.Text) + Convert.ToInt32(Credunits3.Text) + Convert.ToInt32(Credunits4.Text) + Convert.ToInt32(Credunits5.Text) + Convert.ToInt32(Credunits6.Text) + Convert.ToInt32(Credunits7.Text)).ToString();
            Totalcredunits.Text = Totalcredunits.Text;
        }
    }
}
