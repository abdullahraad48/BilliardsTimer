using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PoolGame
{
    public partial class ctrlPoolGame : UserControl
    {
        public ctrlPoolGame()
        {
            InitializeComponent();
        }

        public event EventHandler<TabelCompleteEventArgs> OnTabelComplete;

        private int _Seconds = 0;
        public class TabelCompleteEventArgs : EventArgs
        {
            public string Time { get; }
            public int Second { get; }
            public float HourRate { get; }
            public float TotalFees { get; }

            public TabelCompleteEventArgs(string time , int Second,float HourRate ,float TotalFees )
            {
                this.Time = time;
                this.Second = Second;
                this.HourRate = HourRate;
                this.TotalFees = TotalFees;
            }

        }

        private string _PlayerName = "Player";

        [
            Category("Pool Config"),
            Description("The Player Name")
        ]
        public string PlayerName
        {
            get { return _PlayerName; }
            set 
            {
                _PlayerName = value;

                lblName.Text = value;
            }
        }

        private string _TabelName = "Tabel";

        [
           Category("Pool Config"),
           Description("The table Name.")
        ]
        public string TabelName
        {
            get { return _TabelName; }

            set
            {
                _TabelName = value;

                gpbTabel.Text = value;
            }
        }

        private float _HourlyRate = 10.00F;

        [
          Category("Pool Config"),
          Description("Rate Per Hour.")
        ]
        public float HourlyRate
        {
            get
            {
                return _HourlyRate;
            }
            set
            {
                _HourlyRate = value;

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _Seconds++;

            TimeSpan time = TimeSpan.FromSeconds(_Seconds);
            string str = time.ToString(@"hh\:mm\:ss");
            lblTime.Text = str.ToString();
            lblTime.Refresh();

        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if(btnStartStop.Text == "Start")
            {
                timer1.Start();
                btnStartStop.Text = "Stop";

            }
            else
            {
                timer1.Stop();
                btnStartStop.Text = "Start";
            }
        }

        public void RaiseOnTableComplete(TabelCompleteEventArgs e)
        {
            OnTabelComplete?.Invoke(this, e);
        }
        public void RaiseOnTableComplete(string time, int Second, float HourRate, float TotalFees)
        {
            RaiseOnTableComplete(new TabelCompleteEventArgs(time, Second, HourRate,TotalFees));
        }
        private void btnEnd_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            float TotalFees = ((float)_Seconds / 60 / 60) * _HourlyRate;
            if (OnTabelComplete != null)
                RaiseOnTableComplete(lblTime.Text, _Seconds, _HourlyRate, TotalFees);
            lblTime.Text = "00:00:00";
            btnStartStop.Text = "Start";
            lblName.Text = "Player";
            _Seconds = 0;
        }
    }
}
