using System;

using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace UserControle
{
    public partial class ctrlCalculatrice : UserControl
    {
        int num = 0;

        public event Action<int> OnCalculationComplete;

        protected virtual void CalculationComplete(int result)
        {
            Action<int> handler = OnCalculationComplete;

            if (handler != null)
            {
                handler(result);
            }
        }
        public ctrlCalculatrice()
        {
            InitializeComponent();
        }

        public double Result { get { return Convert.ToDouble(lblResult.Text); } }


        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int Result = (int.Parse(textBox1.Text)+int.Parse(textBox2.Text));

            lblResult.Text = Result.ToString();

            if(OnCalculationComplete != null)
            {
                CalculationComplete(Result);
            }
        }

        private void ctrlCalculatrice_Load(object sender, EventArgs e)
        {

        }
    }
    };

