using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace SecureVault
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid. Hover over the red icon(s) to see the error.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!clsUserRepository.Login(txtUserName.Text, txtPassword.Text))
            {
                MessageBox.Show("Incorrect username or password", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Login successful", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            lblResult.Text = "Login successful";
            frmMain frm = new frmMain();
            frm.ShowDialog();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid. Hover over the red icon(s) to see the error.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsUserRepository.enRegisterResult result =
                clsUserRepository.Register(txtUserName.Text, txtPassword.Text);

            switch (result)
            {
                case clsUserRepository.enRegisterResult.Success:
                    MessageBox.Show("Register successful", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblResult.Text = "Register successful";

                    frmMain frm = new frmMain();
                    frm.ShowDialog();
                    txtPassword.Clear();   
                    break;

                case clsUserRepository.enRegisterResult.UserExists:
                    MessageBox.Show("This user name already exists", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                case clsUserRepository.enRegisterResult.InvalidUsername:
                    MessageBox.Show("Invalid user name (empty, or contains ';')", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                case clsUserRepository.enRegisterResult.WeakPassword:
                    MessageBox.Show("The password must contain at least 8 characters", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }

        }

        
        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            string error = "";

            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                error = "This field is required!";
            }
            else if (txtUserName.Text.IndexOf(';') >= 0)
            {
                error = "The user name cannot contain ';'";
            }

            e.Cancel = error != "";
            errorProvider1.SetError(txtUserName, error);   
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            string error = "";

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                error = "This field is required!";
            }

            e.Cancel = error != "";
            errorProvider1.SetError(txtPassword, error);
        }
    }
}