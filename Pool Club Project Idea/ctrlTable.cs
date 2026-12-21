using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms;

namespace Pool_Club_Project_Idea
{
    public partial class ctrlTable : UserControl
    {
        public ctrlTable()
        {
            InitializeComponent();
        }

        public class TableCompletedEventArgs : EventArgs
        { 
            public string PlayerName { get; }
            public string TableName { get; }
            public TimeSpan TimeConsumed { get; }
            public decimal HourlyRate {  get; }
            public decimal TotalFees {  get; }
            public TableCompletedEventArgs(string PlayerName, string TableName, TimeSpan timeConsumed, decimal hourlyRate, decimal fees)
            {
                this.PlayerName = PlayerName;
                this.TableName = TableName;
                TimeConsumed = timeConsumed;
                HourlyRate = hourlyRate;
                TotalFees = fees;
            }
        }

        public event EventHandler<TableCompletedEventArgs> GameCompleted;

        private decimal CalculateFees(TimeSpan TotalTimeConsumed)
        {
            return ((decimal)TotalTimeConsumed.TotalSeconds) * _Rate / 3600;
        }
        private void OnGameCompleted()
        {
            OnGameCompleted(new TableCompletedEventArgs(_PlayerName, _TableName,
                _stopwatch.Elapsed, _Rate, CalculateFees(_stopwatch.Elapsed)));
        }

        protected virtual void OnGameCompleted(TableCompletedEventArgs e)
        {
            GameCompleted?.Invoke(this, e);
        }

        private Stopwatch _stopwatch = new Stopwatch();
        private bool _IsRunning = false;
        private decimal _Rate = 10;
        [Category("Pool Config"),
        Description("Rate per hour.")
        ]
        public decimal Rate
        {
            get 
            { 
                return _Rate;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(Rate), "Le tarif ne peut pas être négatif.");
                _Rate = value;
            }
        }

        private string _PlayerName = "Player Name";
            [
            Category("Pool Config"),
            Description("The player Name.")
            ]
        public string PlayerName
        {
            get
            {
                return _PlayerName;
            }
            set
            {
                _PlayerName = value;
                lblPlayerName.Text = _PlayerName;

            }
        }


        private string _TableName = "Table";
        [
        Category("Pool Config"),
        Description("The table Name.")
        ]
        public string TableName {
            get { return _TableName; }
            set { _TableName = value; gbTableInfo.Text = _TableName; }
        }
        
        private void btnStart_Click(object sender, EventArgs e)
        {
            _IsRunning = !_IsRunning;

            if (_IsRunning)
            {
                _stopwatch.Start();
                TableTimer.Start();
            }
            else
            {
                TableTimer.Stop();
                _stopwatch.Stop();

                AfficherTemps();
            }
            btnStart.Text = _IsRunning ? "Stop" : "Start";
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            TableTimer.Stop();
            _stopwatch.Stop();

            TimeSpan elapsed = _stopwatch.Elapsed;

            if (elapsed.TotalSeconds >= 1)
            {
                OnGameCompleted();
            }

            _stopwatch.Reset();
            AfficherTemps();

            _IsRunning = false;
            btnStart.Text = "Start";

        }

        private void AfficherTemps()
        {
            lblTimer.Text = _stopwatch.Elapsed.ToString(@"hh\:mm\:ss");
        }

        private void TableTimer_Tick(object sender, EventArgs e)
        {
            AfficherTemps();
        }
    }
}
