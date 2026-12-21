// ============================================================================
//  ctrlTrafficLight.cs  : ton code, avec des repères  ">>> À MODIFIER n°X"
//
//  n°1  Validation des durées (RedTime, OrangeTime, GreenTime)   [OBLIGATOIRE]
//  n°2  Afficher la valeur de départ dans Start()                 [conseillé]
//  n°3  Renommer lblLigntTimer en lblLightTimer (Ctrl+R, R)       [conseillé]
//  n°4  Ajouter la méthode Reset()                                [consigne B2]
//  n°5  Ajouter l'event LightChanged                              [consigne B3, facultatif]
//
//  Je n'ai pas compilé ce fichier (WinForms n'est pas disponible ici).
// ============================================================================
using System;
using System.Drawing;
using System.Windows.Forms;
using Traffic_Light_Project.Properties;

namespace Traffic_Light_Project
{
    public partial class ctrlTrafficLight : UserControl
    {

        public enum enCurrentLight { RedLight = 0, OrangeLight, GreenLight };
        private enCurrentLight _CurrentLight = enCurrentLight.RedLight;
        public class TrafficLightEventArgs : EventArgs
        {
            public enCurrentLight PreviousLight { get; }
            public enCurrentLight CurrentLight { get; }
            public int LightDuration { get; }

            public TrafficLightEventArgs(enCurrentLight previousLight, enCurrentLight CurrentLight, int LightDuration)
            {
                this.PreviousLight = previousLight;
                this.CurrentLight = CurrentLight;
                this.LightDuration = LightDuration;
            }
        }
        public ctrlTrafficLight()
        {
            InitializeComponent();
        }

        // >>> À MODIFIER n°5 (facultatif) : ajouter ici un event unique
        //     public event EventHandler<TrafficLightEventArgs> LightChanged;
        //     protected virtual void OnLightChanged(TrafficLightEventArgs e)
        //     {
        //         LightChanged?.Invoke(this, e);
        //     }
        //     Puis, dans _ChangeLight(), appelle OnLightChanged(...) après CHAQUE
        //     changement de couleur (juste à côté de chaque RaiseXxxLightOn).

        public event EventHandler<TrafficLightEventArgs> RedLightOn;
        private void RaiseRedLightOn(enCurrentLight previous)
        {
            RaiseRedLightOn(new TrafficLightEventArgs(previous, enCurrentLight.RedLight, _RedTime));
        }
        protected virtual void RaiseRedLightOn(TrafficLightEventArgs e)
        {
            RedLightOn?.Invoke(this, e);
        }


        public event EventHandler<TrafficLightEventArgs> OrangeLightOn;
        private void RaiseOrangeLightOn(enCurrentLight previous)
        {
            RaiseOrangeLightOn(new TrafficLightEventArgs(previous, enCurrentLight.OrangeLight, _OrangeTime));
        }
        protected virtual void RaiseOrangeLightOn(TrafficLightEventArgs e)
        {
            OrangeLightOn?.Invoke(this, e);
        }


        public event EventHandler<TrafficLightEventArgs> GreenLightOn;
        private void RaiseGreenLightOn(enCurrentLight previous)
        {
            RaiseGreenLightOn(new TrafficLightEventArgs(previous, enCurrentLight.GreenLight, _GreenTime));
        }
        protected virtual void RaiseGreenLightOn(TrafficLightEventArgs e)
        {
            GreenLightOn?.Invoke(this, e);
        }

        public enCurrentLight CurrentLight
        {
            get
            {
                return _CurrentLight;
            }

            set
            {

                _CurrentLight = value;

                // >>> À MODIFIER n°3 : le contrôle s'appelle "lblLigntTimer" (faute de frappe).
                //     Renomme-le "lblLightTimer" avec Ctrl+R, R : Visual Studio corrige
                //     tous les endroits d'un coup, y compris le Designer.
                switch (_CurrentLight)
                {
                    case enCurrentLight.RedLight:
                        pbTrafficLight.Image = Resources.Red;
                        lblLigntTimer.ForeColor = Color.Red;
                        _CurrentCountDownValue = RedTime;

                        lblLigntTimer.Text = _CurrentCountDownValue.ToString();
                        break;
                    case enCurrentLight.OrangeLight:
                        pbTrafficLight.Image = Resources.Orange;
                        lblLigntTimer.ForeColor = Color.Orange;
                        _CurrentCountDownValue = OrangeTime;
                        lblLigntTimer.Text = _CurrentCountDownValue.ToString();
                        break;
                    case enCurrentLight.GreenLight:
                        pbTrafficLight.Image = Resources.Green;
                        lblLigntTimer.ForeColor = Color.Green;
                        _CurrentCountDownValue = GreenTime;
                        lblLigntTimer.Text = _CurrentCountDownValue.ToString();
                        break;
                    default:
                        lblLigntTimer.ForeColor = Color.Red;
                        _CurrentCountDownValue = RedTime;
                        lblLigntTimer.Text = _CurrentCountDownValue.ToString();
                        break;
                }

            }

        }

        private int _RedTime = 10;
        private int _OrangeTime = 3;
        private int _GreenTime = 10;
        private int _CurrentCountDownValue;

        // >>> À MODIFIER n°1 (OBLIGATOIRE) : valider les trois durées.
        //     Sans validation, RedTime = 0 fait changer le feu à CHAQUE tick :
        //     le compte à rebours repart à 0 et les couleurs défilent chaque seconde.
        //     Remplace le "set" des trois propriétés par :
        //
        //     set
        //     {
        //         if (value <= 0)
        //             throw new ArgumentOutOfRangeException(nameof(RedTime),
        //                 "La durée doit être supérieure à 0.");
        //         _RedTime = value;
        //     }
        //
        //     (idem pour OrangeTime et GreenTime : change le nameof et le champ)
        public int RedTime
        {
            get
            {
                return _RedTime;
            }
            set
            {
                _RedTime = value;   // <<< n°1 : à remplacer
            }
        }

        public int OrangeTime
        {
            get
            {
                return _OrangeTime;
            }
            set
            {
                _OrangeTime = value;   // <<< n°1 : à remplacer
            }
        }

        public int GreenTime
        {
            get
            {
                return _GreenTime;
            }
            set
            {
                _GreenTime = value;   // <<< n°1 : à remplacer
            }
        }

        // true  = le feu change tout seul quand son compte à rebours arrive à 0
        // false = le feu est "piloté" de l'extérieur (c'est le cas de Feu2)
        public bool AutoChange { get; set; } = true;


        public int GetCurrentTime()
        {

            switch (_CurrentLight)
            {
                case enCurrentLight.OrangeLight:
                    return OrangeTime;

                case enCurrentLight.GreenLight:
                    return GreenTime;
                case enCurrentLight.RedLight:
                    return RedTime;
                default: return RedTime;
            }
        }



        public void Start()
        {
            _CurrentCountDownValue = GetCurrentTime();

            // >>> À MODIFIER n°2 : afficher la valeur de départ tout de suite,
            //     sinon le label reste vide jusqu'au premier tick :
            //     lblLigntTimer.Text = _CurrentCountDownValue.ToString();

            timer1.Start();
        }

        public void Stop()
        {
            timer1.Stop();
        }

        // >>> À MODIFIER n°4 : ajouter ici la méthode publique Reset().
        //     Spécification : remet le feu au ROUGE avec le compte à rebours à RedTime.
        //     À toi de décider : le timer continue-t-il de tourner après Reset() ou
        //     s'arrête-t-il ? Écris ton choix et sa raison en commentaire.
        //     Indice : le setter de CurrentLight fait déjà presque tout le travail.



        private enCurrentLight _LightAfterOrangeGreenOrRed;


        private void _ChangeLight()
        {


            switch (_CurrentLight)
            {
                case enCurrentLight.RedLight:
                    _LightAfterOrangeGreenOrRed = enCurrentLight.GreenLight;
                    CurrentLight = enCurrentLight.OrangeLight;
                    RaiseOrangeLightOn(enCurrentLight.RedLight);
                    break;

                case enCurrentLight.OrangeLight:
                    if (_LightAfterOrangeGreenOrRed == enCurrentLight.GreenLight)
                    {
                        CurrentLight = enCurrentLight.GreenLight;
                        RaiseGreenLightOn(enCurrentLight.OrangeLight);
                    }
                    else
                    {
                        CurrentLight = enCurrentLight.RedLight;
                        RaiseRedLightOn(enCurrentLight.OrangeLight);
                    }

                    break;

                case enCurrentLight.GreenLight:
                    _LightAfterOrangeGreenOrRed = enCurrentLight.RedLight;
                    CurrentLight = enCurrentLight.OrangeLight;
                    RaiseOrangeLightOn(enCurrentLight.GreenLight);

                    break;

                default:
                    pbTrafficLight.Image = Resources.Red;
                    break;
            }


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (_CurrentCountDownValue > 0)
            {
                _CurrentCountDownValue--;
                lblLigntTimer.Text = _CurrentCountDownValue.ToString();

            }
            if (_CurrentCountDownValue == 0 && AutoChange == true)
            {
                _ChangeLight();
            }

        }

        public static string GetLightColorName(enCurrentLight currentLight)
        {
            switch (currentLight)
            {
                case enCurrentLight.RedLight:
                    return "Red Light";
                case enCurrentLight.OrangeLight:
                    return "Orange Light";
                case enCurrentLight.GreenLight:
                    return "Green Light";
                default:
                    return "Unknown";
            }
        }
    }
}