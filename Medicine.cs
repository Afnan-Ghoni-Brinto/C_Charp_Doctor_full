using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Doctorpart
{
    public partial class Medicine : Form
    {
        public Medicine()
        {
            InitializeComponent();
        }
        private void GetAppData()
        {
            try
            {
                var query = "Select * from Medicine";
                var result = DbAccessHelper.GetQueryData(query);
                if (result.HasError) { MessageBox.Show(result.Message); return; }
                this.cbA.DisplayMember = "Appointment_ID";
                this.cbA.ValueMember = "Med_ID";
                this.cbA.DataSource = result.Data;
                this.cbA.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void LoadD()
        {
            try
            {
                var query = "Select * from Medicine ";

                var result = DbAccessHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
             
                this.dgvMed.DataSource = result.Data;
                this.dgvMed.Refresh();
                this.dgvMed.ClearSelection();

            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
        public void Reset()
        {   cbA.Text = txtMN.Text= string.Empty;
            txtMID.Text = "Auto Generated";
        }
        private void dgvApp_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            var rowIndex = e.RowIndex;
            var data = this.dgvMed.Rows[rowIndex];
            var Appid = data.Cells[1].Value.ToString();
            var MedID = data.Cells[0].Value.ToString();
            var MName = data.Cells[2].Value.ToString();

            cbA.Text = Appid;
            txtMID.Text = MedID;
            txtMN.Text = MName;

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            int id;
            if (!int.TryParse(txtMID.Text, out id))
            {
                MessageBox.Show("Please select a row first!");
                return;

            }
            try
            {
                var query = "DELETE FROM Medicine WHERE Med_ID=" + txtMID.Text;

                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.LoadD();
                this.Reset();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            this.LoadD();
        }

        private void Medicine_Load(object sender, EventArgs e)
        {
            this.LoadD();
        }

        private void Medicine_Load_1(object sender, EventArgs e)
        {
            this.LoadD();
            this.GetAppData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string M = txtMN.Text;
            string c = cbA.Text;
            if (string.IsNullOrWhiteSpace(M)||string.IsNullOrWhiteSpace(c))
            {
                MessageBox.Show("Medicine name and Appointment ID are required.");
                return;
            }
            try
            {
                int id;
                var query = string.Empty;

                if (!int.TryParse(txtMID.Text, out id))
                {
                    query = "INSERT INTO Medicine(MedicineName,Appointment_ID) values ('" + M + "','"+c+"')";
                }
                else
                {
                    query = "UPDATE Medicine SET MedicineName='" + M + "',Appointment_ID='"+c+"' where Med_id=" + txtMID.Text;
                }
                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                MessageBox.Show("saved.");
                this.LoadD();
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

        private void btnLoad_Click_1(object sender, EventArgs e)
        {
            this.Reset();
            this.LoadD();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
