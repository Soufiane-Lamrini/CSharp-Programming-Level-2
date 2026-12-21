using System;
using System.IO;
using System.Windows.Forms;

namespace Traffic_Light_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private clsLogger _logger;
        private void Form1_Load(object sender, EventArgs e)
        {
            // On s'abonne AVANT de démarrer les feux
            Feu1.RedLightOn += Feu1_RedLightOn;
            Feu1.GreenLightOn += Feu1_GreenLightOn;
            Feu1.OrangeLightOn += Feu1_OrangeLightOn;

            Feu1.RedTime = 15;
            _logger = new clsLogger(LogToListBox);


            Feu2.AutoChange = false;

            // >>> À MODIFIER n°7 : les durées de Feu2 doivent correspondre au cycle de Feu1,
            //     et être fixées AVANT "CurrentLight = ..." (le setter lit ces durées).
            //     Cycle de Feu1 : Vert 10 -> Orange 3 -> Rouge 15 -> Orange 3 -> Vert
            //       Feu2.RedTime    = Feu1.GreenTime + Feu1.OrangeTime;   // 13
            //       Feu2.GreenTime  = Feu1.RedTime;                       // 15
            //       Feu2.OrangeTime = Feu1.OrangeTime;                    // 3
            //     Vérification : 13 + 15 + 3 = 31 = 10 + 3 + 15 + 3 (le même cycle total).

            Feu1.CurrentLight = ctrlTrafficLight.enCurrentLight.GreenLight;
            Feu2.CurrentLight = ctrlTrafficLight.enCurrentLight.RedLight;
            Feu1.Start();
            Feu2.Start();
        }

        private void _LogLightInfo(object sender, ctrlTrafficLight.TrafficLightEventArgs e)
        {
            ctrlTrafficLight light = (ctrlTrafficLight)sender;
            string heure = DateTime.Now.ToString("HH:mm:ss");
            string message = $"{light.Name} : {ctrlTrafficLight.GetLightColorName(e.PreviousLight)} -> " +
                      $"{ctrlTrafficLight.GetLightColorName(e.CurrentLight)} ({e.LightDuration}s) - {heure}";
            _logger.Log(message);
        }

        private void Feu1_GreenLightOn(object sender, ctrlTrafficLight.TrafficLightEventArgs e)
        {
            Feu2.CurrentLight = ctrlTrafficLight.enCurrentLight.RedLight;
        }

        private void Feu1_RedLightOn(object sender, ctrlTrafficLight.TrafficLightEventArgs e)
        {
            Feu2.CurrentLight = ctrlTrafficLight.enCurrentLight.GreenLight;
        }

        private void Feu1_OrangeLightOn(object sender, ctrlTrafficLight.TrafficLightEventArgs e)
        {
            if (e.PreviousLight == ctrlTrafficLight.enCurrentLight.RedLight)
                Feu2.CurrentLight = ctrlTrafficLight.enCurrentLight.OrangeLight;
        }

        public void LogToListBox(string message)
        {
            string ligne = $"{message}";

            lsLogFeu.Items.Add(ligne);

            lsLogFeu.TopIndex = lsLogFeu.Items.Count - 1;
        }

        public void LogToFile(string message)
        {
            using (StreamWriter writer = new StreamWriter("traffic_log.txt", true)) // true = ajouter
            {
                writer.WriteLine(message);
            }
        }

        private void chkLog_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLogScreen.Checked)
            {
                _logger.AddMethod(LogToListBox);
            }
            else
            {
                _logger.RemoveMethod(LogToListBox);
            }
        }

        private void chkFile_CheckedChanged(object sender, EventArgs e)
        {
            if (chkFile.Checked)
            {
                _logger.AddMethod(LogToFile);
            }
            else
            {
                _logger.RemoveMethod(LogToFile);
            }
        }

    }
}