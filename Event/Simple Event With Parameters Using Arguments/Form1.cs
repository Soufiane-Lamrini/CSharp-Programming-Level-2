using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Simple_Event_With_Parameters_Using_Arguments
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void userControl11_OnPriceCalculated(object sender, UserControl1.PriceCalculatedEventArgs e)
        {
            MessageBox.Show("Prix HT: " + e.HT.ToString() + " | Taux: " + e.TVA.ToString() +
                "% | Prix TTC: " + e.TTC.ToString());
        }
    }
}
