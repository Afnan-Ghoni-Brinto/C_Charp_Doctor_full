using System;
using System.Collections;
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
    public partial class Appointment : Form
    {
        public Appointment()
        {
            InitializeComponent();
        }
        private void GetAppData()
        {
            try
            {
                var query = "Select * from Patient";
                var result = DbAccessHelper.GetQueryData(query);
                if (result.HasError) { MessageBox.Show(result.Message); return; }
                this.cb1.DisplayMember = "Patient_ID";
                this.cb1.ValueMember = "Appointment_ID";
                this.cb1.DataSource = result.Data;
                this.cb1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void Reset()
        {
            dtp.Text = cb.Text = string.Empty;
            txtAuto.Text = "Auto Generated";
        }
        private void LoadApp()
        {
            try
            {
                var query = "Select * from Appointment ";
                var result = DbAccessHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.dgvApp.AutoGenerateColumns = false;
                this.dgvApp.DataSource = result.Data;
                this.dgvApp.Refresh();
                this.dgvApp.ClearSelection();

            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
        private void Appointment_Load(object sender, EventArgs e)
        { this.LoadApp();
            this.GetAppData();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            string c = cb1.Text;
            string stat = cb.SelectedItem == null ? string.Empty : cb.SelectedItem.ToString();
            DateTime dot = dtp.Value;
            if (string.IsNullOrWhiteSpace(stat))
            {
                MessageBox.Show("Status and Patient ID are required.");
                return;
            }
            try
            {
                int id;
                var query=string.Empty;
               
                if (!int.TryParse(txtAuto.Text, out id))
                {
                    query = "INSERT INTO Appointment (Status, Date,Patient_ID) VALUES ('"
               + stat + "','"
               + dot.ToString("MM-dd-yyyy") + "','"+ c +"')";
                }
                else
                {
                    query = "UPDATE appointment SET status='" + stat + "', Patient_ID='"+c+"' where appointment_id=" + txtAuto.Text;
                }
                
                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                MessageBox.Show("saved.");
                this.LoadApp();
                this.Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }  
        }
        private void dgvApp_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
            var rowIndex = e.RowIndex;
            var data = this.dgvApp.Rows[rowIndex];
            var Appid = data.Cells[0].Value.ToString();
            var date = data.Cells[2].Value.ToString();
            var status = data.Cells[3].Value.ToString();
            var PatID = data.Cells[1].Value.ToString();
          
            txtAuto.Text = Appid;
            cb1.Text= PatID;
            dtp.Text = date;
            cb.Text= status;
    }
        private void btnLoad_Click(object sender, EventArgs e)
        {
            this.LoadApp();

        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            this.Reset();
            this.LoadApp();
        }
        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtAuto.Text, out id))
            {
                MessageBox.Show("Please select a row first!");
                return;

            }
            try
            {
                var query = "DELETE FROM Appointment WHERE Appointment_ID=" + txtAuto.Text;

                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.LoadApp();
                this.Reset();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
    }
    }
