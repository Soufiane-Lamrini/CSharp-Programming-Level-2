using System;
using System.Windows.Forms;

namespace SecureVault
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHasher_Click(object sender, EventArgs e)
        {
            txtOutput.Text = clsCrypto.ComputeHash(txtInput.Text);
            lblLength.Text = $"Longueur : {txtOutput.Text.Length}";
        }
    }
}
