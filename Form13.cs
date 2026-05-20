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
    public partial class Form13 : Form
    {
        public Form13()
        {
            InitializeComponent();
        }

        private void ShowBtn_Click(object sender, EventArgs e)
        {
           
            {
                int InitialValue = 0;
                int numTimesDisplay;


                numTimesDisplay = Convert.ToInt32(NumberBox.Text);

                Displaylistbox.Items.Clear();

                do
                {

                    Displaylistbox.Items.Add(Countrybox.Text);
                    InitialValue++;

                } while (InitialValue <= numTimesDisplay);
            }
         
        }

        private void Countrybox_SelectedIndexChanged(object sender, EventArgs e)
        {

            {
                Countrybox.Items.Add("South Korea");
                Countrybox.Items.Add("Thailand");
                Countrybox.Items.Add("Hawaii");
                Countrybox.Items.Add("Hong Kong");
                Countrybox.Items.Add("Canada");
                Countrybox.Items.Add("Japan");


                Countrybox.SelectedIndex = 0;
            }
        }

        private void Form13_Load(object sender, EventArgs e)
        {

        }
    }
}
