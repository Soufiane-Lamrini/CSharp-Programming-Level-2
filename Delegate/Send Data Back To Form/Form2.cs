using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Send_Data_Back_To_Form
{
    public partial class Form2 : Form
    {
        public delegate void DataBackHandler(object sender, int PersonID);

        public event DataBackHandler DataBack;
        public Form2()
        {
            InitializeComponent();
        }

        private void btnSendDataBack_Click(object sender, EventArgs e)
        {
            int PersonID = int.Parse(txtPeronID.Text);

            DataBack?.Invoke(this, PersonID);
            
            this.Close();
        }
    }
}
