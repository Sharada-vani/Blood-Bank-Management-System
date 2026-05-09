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
    public partial class viewstock : Form
    {
        public viewstock()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=bloodbankproject;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False");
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
        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            new home().Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Home1().Show();
        }

        private void viewstock_Load(object sender, EventArgs e)
        {
            populate();
        }
    }
}
