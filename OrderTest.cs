using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Doctorpart
{
    public partial class OrderTest : Form
    {
        public OrderTest()
        {
            InitializeComponent();
        }
        private void GetAppData()
        {
            try
            {
                var query = "Select * from Appointment";
                var result = DbAccessHelper.GetQueryData(query);
                if (result.HasError) { MessageBox.Show(result.Message); return; }
                this.cb.DisplayMember = "Appointment_ID";
                this.cb.ValueMember = "Test_ID";
                this.cb.DataSource = result.Data;
                this.cb.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void LoadO()
        {
            try
            {
                var query = "Select * from Test";
                var result = DbAccessHelper.GetQueryData(query);
                if (result.HasError) { MessageBox.Show(result.Message); return; }
                this.dgvO.AutoGenerateColumns = false;
                this.dgvO.DataSource = result.Data;
                this.dgvO.Refresh();
                this.Reset();
                this.dgvO.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void Reset()
        {dtpT.Text = txtTN.Text = cb.Text = string.Empty;
          txtTID.Text = "AUTO GENERATED";
          this.dgvO.ClearSelection();
        }
        private void Appointment_Load(object sender, EventArgs e)
        {
            this.LoadO();
            this.GetAppData();
        }
        private void dgvApp_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var rowIndex = e.RowIndex;
            var data = this.dgvO.Rows[rowIndex];
            var Tid = data.Cells[0].Value.ToString();
            var Tn = data.Cells[1].Value.ToString();
            var date = data.Cells[2].Value.ToString();
            var Aid = data.Cells[3].Value.ToString();

            txtTID.Text = Tid;
            cb.Text = Aid;
            txtTN.Text = Tn;
            dtpT.Text = date;
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {

            int id;
            if (!int.TryParse(txtTID.Text, out id))
            {
                MessageBox.Show("Please select a row first!");
                return;

            }
            try
            {
                var query = "DELETE FROM Test WHERE Test_ID=" + txtTID.Text;

                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.LoadO();
                this.Reset();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }

        }
        private void Medicine_Load(object sender, EventArgs e)
        {
            this.LoadO();
        }
        private void Medicine_Load_1(object sender, EventArgs e)
        {
            this.LoadO();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            string TN = txtTN.Text;
            string AID= cb.Text;
            DateTime dop = dtpT.Value;
            if (string.IsNullOrWhiteSpace(dop.ToString()) || string.IsNullOrWhiteSpace(TN))
            {
                MessageBox.Show("Test Name,Result and Dates are required.");
                return;
            }
          
            try
            {
                int id;
                var query = string.Empty;

                if (!int.TryParse(txtTID.Text, out id))
                {
                    query = "INSERT INTO Test(TestName,Date,Appointment_ID) values ('" + TN + "','"+dop + "','"+AID + "')";
                }
                else
                {
                    query = "UPDATE Test SET TestName='"+TN+"',Date='"+dop+"' where Test_id=" + txtTID.Text;
                }
                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                MessageBox.Show("saved.");
                this.LoadO();
                this.Reset();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                throw;
            }
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            this.Reset();
        }
        private void btnLoad_Click(object sender, EventArgs e)
        {
            this.LoadO();
        }

    }  
}
