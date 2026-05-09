using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sampleproject
{
    public partial class Home1 : Form
    {
        public Home1()
        {
            InitializeComponent();
        }

        private void addDonorToolStripMenuItem_Click(object sender, EventArgs e)
        {

            this.Hide();
            new add().Show();
        }

        private void viewDonorDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            this.Hide();
            new viewdonotb().Show();
        }

        private void searchDonorToolStripMenuItem_Click(object sender, EventArgs e)
        {

            this.Hide();
            new search().Show();
        }

        private void manageBloodStockToolStripMenuItem_Click(object sender, EventArgs e)
        {

            this.Hide();
            new stock().Show();
        }

        private void viewStockToolStripMenuItem_Click(object sender, EventArgs e)
        {

            this.Hide();
            new viewstock().Show();
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }

        private void cityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            new city().Show();
        }

        private void donorToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
