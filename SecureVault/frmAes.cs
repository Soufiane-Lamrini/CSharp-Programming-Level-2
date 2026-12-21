using System;
using System.Security.Cryptography;  
using System.Windows.Forms;

namespace SecureVault
{
    public partial class frmAes : Form
    {
        public frmAes()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnChiffrer_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(txtKey.Text))
            {
                MessageBox.Show("La clé est vide", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                txtResult.Text = clsCrypto.Encrypt(txtInput.Text, txtKey.Text);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Clé invalide", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (CryptographicException)
            {
                MessageBox.Show("Erreur pendant le chiffrement", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDechiffrer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtKey.Text))
            {
                MessageBox.Show("La clé est vide", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtResult.Text))
            {
                MessageBox.Show("Aucun texte chiffré à déchiffrer", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                txtInput.Text = clsCrypto.Decrypt(txtResult.Text, txtKey.Text);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Clé invalide", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Le texte n'est pas un Base64 valide", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (CryptographicException)
            {
                MessageBox.Show("Clé incorrecte ou données corrompues", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}