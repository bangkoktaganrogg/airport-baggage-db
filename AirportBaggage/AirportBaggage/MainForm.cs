using System;
using System.Collections.Generic;
using System.ComponentModel;
using SD = System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirportBaggage
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void luggage_Click(object sender, EventArgs e)
        {
            luggage newForm1 = new luggage();
            newForm1.Show();
        }

        private void passenger_Click(object sender, EventArgs e)
        {
            passenger newForm1 = new passenger();
            newForm1.Show();
        }

        private void airport_Click(object sender, EventArgs e)
        {
            airport newForm1 = new airport();
            newForm1.Show();
        }

        private void info_luggage_Click(object sender, EventArgs e)
        {

            info_luggage newForm1 = new info_luggage();
            newForm1.Show();
        }

        private void function_Click(object sender, EventArgs e)
        {

            function newForm1 = new function();
            newForm1.Show();
        }
    }
}
