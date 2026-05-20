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
    public partial class Form14 : Form
    {
        public Form14()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

            Form12 frm12 = new Form12();
            frm12.Show();
            Form13 frm13 = new Form13();
            frm13.Show();

        }

        private void mIDTERMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            Form13 frm13 = new Form13();
            frm13.Show();
        }

        private void wINDOWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form13 frm13 = new Form13();
            frm13.Show();
        }

        private void pRELIMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form7 frm7 = new Form7();
            frm7.Show();
        }
    }
}
