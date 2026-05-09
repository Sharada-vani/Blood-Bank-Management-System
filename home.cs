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
    public partial class home : Form
    {
        public home()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            add a = new add();
            this.Hide();
            new add().Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            new search().Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            new stock().Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            new viewdonor().Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            new viewstock().Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Home1().Show();
        }
    }
}
