using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pool_Club_Project_Idea
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ctrlTable_GameCompleted(object sender, ctrlTable.TableCompletedEventArgs e)
        {
            string duree = e.TimeConsumed.ToString(@"hh\:mm\:ss");

            MessageBox.Show(
                $"Table : {e.TableName}\n" +
                $"Joueur : {e.PlayerName}\n" +
                $"Durée : {duree}\n" +
                $"Tarif : {e.HourlyRate:F2} / heure\n" +
                $"Total : {e.TotalFees:F2}",
                "Partie terminée");
        }

    }
}
