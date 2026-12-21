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
    public partial class UserControl1 : UserControl
    {

        public class PriceCalculatedEventArgs : EventArgs
        {
            public float TTC { get; }
            public int HT { get; }
            public float TVA { get; }

            public PriceCalculatedEventArgs(float TTC, int HT, float TVA)
            {
                this.TTC = TTC;
                this.HT = HT;
                this.TVA = TVA;
            }
        }

        public event EventHandler<PriceCalculatedEventArgs> OnPriceCalculated;

        public void RaiseOnPriceCalculated(float TTC, int HT, float TVA)
        {
             RaiseOnPriceCalculated(new PriceCalculatedEventArgs(TTC, HT, TVA));
        }

        protected virtual void RaiseOnPriceCalculated(PriceCalculatedEventArgs e)
        {
            OnPriceCalculated?.Invoke(this, e);
        }

        public UserControl1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int HT = Convert.ToInt32(txtHT.Text);
            float TVA = Convert.ToSingle(txtTVA.Text);
            float TTC = HT + (HT * TVA / 100);

            lblResult.Text = TTC.ToString()+ "$";

            if (OnPriceCalculated != null)
                RaiseOnPriceCalculated(TTC, HT, TVA);
        }
    }
}
