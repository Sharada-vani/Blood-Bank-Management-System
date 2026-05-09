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
    public partial class add : Form
    {
        public add()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=bloodbankproject;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False");
         private void reset()
        {
            txtid.Text = "";
            txtname.Text = "";
            txtage.Text = "";
            cmbgender.SelectedIndex = -1;
            txtcon.Text = "";
            cmbgroup.SelectedIndex = -1;
            txtcity.Text = "";
            txtadd.Text = "";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            new home().Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Home1().Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtid.Text == "" || txtname.Text == "" || txtage.Text == "" ||
                cmbgender.SelectedIndex == -1 || txtcon.Text == "" || cmbgroup.Text == "" || cmbgroup.SelectedIndex == -1 || txtcity.Text == "" || txtadd.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
        
            else
            {
                try
                {
                    //int Contactno = int.Parse(txtcon.Text.ToString());
                    string query = "insert into donor values("+txtid.Text+",'"+txtname.Text+"',"+txtage.Text+",'"+cmbgender.SelectedItem.ToString()+"','"+txtcon.Text+"','"+cmbgroup.SelectedItem.ToString()+"','"+txtcity.Text+"','"+txtadd.Text+"')";
                    con.Open();
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Donor Successfully Saved");
                    con.Close();
                    reset();
                }
                catch(Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }
        

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
            
                string query = "select * from donor where id=" + txtid.Text + "";
                Object obj = CML.ExecuteScalarVal(query);
                DataSet ds = CML.ExecuteDataset(query);
                txtname.Text = ds.Tables[0].Rows[0][1].ToString();
                txtage.Text = ds.Tables[0].Rows[0][2].ToString();
                cmbgender.Text = ds.Tables[0].Rows[0][3].ToString();
                txtcon.Text = ds.Tables[0].Rows[0][4].ToString();
                cmbgroup.Text = ds.Tables[0].Rows[0][5].ToString();
                txtcity.Text = ds.Tables[0].Rows[0][6].ToString();
                txtadd.Text = ds.Tables[0].Rows[0][7].ToString();
      

            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
             try
            {
                if (txtid.Text == "" || txtname.Text == "" || txtage.Text == "" ||
                cmbgender.SelectedIndex == -1 || txtcon.Text == "" || cmbgroup.Text == "" || cmbgroup.SelectedIndex == -1 || txtcity.Text == "" || txtadd.Text == "")
                {
                    MessageBox.Show("Missing Information");
                }
                else
                {
                    con.Open();
                    string query = "update donor set Name='" + txtname.Text + "',Age=" + txtage.Text + ",Gender='" + cmbgender.SelectedItem.ToString() + "',Contact='" + txtcon.Text + "',BloodGroup='" + cmbgroup.SelectedItem.ToString() + "',City='" + txtcity.Text + "',Address='" + txtadd.Text + "' where ID=" + txtid.Text + ";";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Updated");
                    con.Close();
                    reset();
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtid.Text == "" || txtname.Text == "" || txtage.Text == "" ||
                cmbgender.SelectedIndex == -1 || txtcon.Text == "" || cmbgroup.Text == "" || cmbgroup.SelectedIndex == -1 || txtcity.Text == "" || txtadd.Text == "")
                {
                    MessageBox.Show("Missing Information");
                }
                else
                {
                    con.Open();
                    string query = "Delete from donor where ID=" + txtid.Text + ";";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Deleted Successfully");
                    con.Close();
                    reset();
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }
    }
}
