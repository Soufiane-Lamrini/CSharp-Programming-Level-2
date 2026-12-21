using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserControle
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

        private void button1_Click(object sender, EventArgs e)
        {
            //ctrlCalculatrice ctrlCalculatrice4 = new ctrlCalculatrice(10);

            //this.Controls.Add(ctrlCalculatrice4);

            //ctrlCalculatrice4.Location = new Point(50, 50);

            Form2 frm = new Form2();
            frm.ShowDialog();
        }
    }
    }

