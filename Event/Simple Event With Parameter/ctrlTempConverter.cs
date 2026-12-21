using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Simple_Event_With_Parameter
{
    public partial class ctrlTempConverter : UserControl
    {
        private float _Result;

        public event Action<float> onConvertComplete;

        protected virtual void ConvertComplete(float Result)
        {
            Action<float> handler = onConvertComplete;
            if (handler != null)
            {
                handler(Result);
            }
        }
        public ctrlTempConverter()
        {
            InitializeComponent();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            float Temp;
            if (float.TryParse(txtTemp.Text.Trim(), out Temp))
            {
                _Result = (Temp * 9 / 5) + 32;
                lblResult.Text = _Result.ToString();
                ConvertComplete(_Result);
            }
            else
            {
                MessageBox.Show("Veuillez entrer un nombre valide.");
                txtTemp.Focus();
            }
        }
    }
}
