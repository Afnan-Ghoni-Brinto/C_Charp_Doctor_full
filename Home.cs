using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Doctorpart
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var query = "Select * from Users";
                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                SqlDataAdapter adp= new SqlDataAdapter(query,con);
                DataSet ds= new DataSet();
                adp.Fill(ds);
                con.Close();
                DataTable dt= ds.Tables[0];
                this.dgv.DataSource = dt;
                this.dgv.Refresh();
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                var query = "Select * from Appointment";
                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                SqlDataAdapter adp = new SqlDataAdapter(query, con);
                DataSet ds = new DataSet();
                adp.Fill(ds);
                con.Close();
                DataTable dt = ds.Tables[0];
                this.dgv.DataSource = dt;
                this.dgv.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtUsers_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.MainPanel.Controls.Clear();
            var form = new OrderTest();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.MainPanel.Controls.Add(form);
            form.Show();
        }

        private void btnAppoinments_Click(object sender, EventArgs e)
        {
            this.MainPanel.Controls.Clear();
            var form = new Appointment();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.MainPanel.Controls.Add(form);
            form.Show();
        }

        private void btnDiagnose_Click(object sender, EventArgs e)
        {
            this.MainPanel.Controls.Clear();
            var form = new Diagnosis();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.MainPanel.Controls.Add(form);
            form.Show();
        }

        private void btnMedicine_Click(object sender, EventArgs e)
        {
            this.MainPanel.Controls.Clear();
            var form = new Medicine();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.MainPanel.Controls.Add(form);
            form.Show();
        }
    }
}
