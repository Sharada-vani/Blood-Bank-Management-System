using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace sampleproject
{
    public partial class stock : Form
    {
        public stock()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=bloodbankproject;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False");
        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            new home().Show();
        }
        private void populate()
        {
            con.Open();
            string query = "select * from stocktb";
            //Object obj = CML.ExecuteScalarVal(query);
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            stocktb.DataSource = ds.Tables[0];
            con.Close();


        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Home1().Show();
        }
       
        private void button1_Click(object sender, EventArgs e)
        {
            DataSet ds = null;
            try
            {
                string query = "update stocktb set Units=Units+" + txtunits.Text + " where BloodGroup='" + cmbgroup.SelectedItem.ToString() + "'";
                int res = CML.ExecuteUpdate(query);
                if(res>0)
                {
                    ds = CML.ExecuteDataset("select * from stocktb");
                    stocktb.DataSource = ds.Tables[0];
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        private void stock_Load(object sender, EventArgs e)
        {
           populate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataSet ds = null;
            try
            {
                string query = "update stocktb set Units=Units-" + txtunits.Text + " where BloodGroup='" + cmbgroup.SelectedItem.ToString() + "'";
                int res = CML.ExecuteUpdate(query);
                if (res > 0)
                {
                    ds = CML.ExecuteDataset("select * from stocktb");
                    stocktb.DataSource = ds.Tables[0];
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }
    }
}
