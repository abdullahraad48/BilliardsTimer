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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

 

        private void ctrlPoolGame1_OnTabelComplete_1(object sender, ctrlPoolGame.TabelCompleteEventArgs e)
        {
            string TableResults = "";

            TableResults = "Time Consumed " + e.Time;
            TableResults = TableResults + ", Total Seconds= " + e.Second;
            TableResults = TableResults + ", HourlyRate=" + e.HourRate.ToString();
            TableResults = TableResults + ", Total Fees=" + e.TotalFees.ToString();

            MessageBox.Show(TableResults);
        }
    }
}
