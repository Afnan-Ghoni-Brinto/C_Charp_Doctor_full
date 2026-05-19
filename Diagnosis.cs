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
using static System.Net.WebRequestMethods;
using static System.Windows.Forms.AxHost;

namespace Doctorpart
{
    public partial class Diagnosis : Form
    {
        public Diagnosis()
        {
            InitializeComponent();
        }
        
        private void LoadD()
        {
            try
            {
                var query = "Select * from Appointment ";
                var query2 = "Select * from Diagnosis";
                var result = DbAccessHelper.GetQueryData(query);
                var result2 = DbAccessHelper.GetQueryData(query2);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                if (result2.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.dgv1.AutoGenerateColumns = false;
                this.dgv1.DataSource = result.Data;
                this.dgv1.Refresh();
                this.dgv1.ClearSelection();
                this.dgv2.DataSource = result2.Data;
                this.dgv2.Refresh();
                this.dgv2.ClearSelection();

            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
        public void Reset()
        {txtA.Text =txtP.Text= txtD.Text= txtDescription.Text= string.Empty;}
        private void Diagnosis_Load(object sender, EventArgs e)
        {
            this.LoadD();
        }
        private void dgv1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var rowIndex = e.RowIndex;
            var data = this.dgv1.Rows[rowIndex];
            var Appid = data.Cells[0].Value.ToString();
            var PatID = data.Cells[1].Value.ToString();
            txtA.Text = Appid;
            txtP.Text = PatID;
        }
        private void button1_Click(object sender, EventArgs e) //Save buttor
        {
            string  D= txtDescription.Text;
            string AID= txtA.Text;
            if (string.IsNullOrWhiteSpace(D))
            {
                MessageBox.Show("Description are required.");
                return;
            }
       
            try
            {
                int id;
                var query = string.Empty;

                if (!int.TryParse(txtD.Text, out id))
                {
                    query = "INSERT INTO Diagnosis(Description,Appointment_ID) values ('" + D + "','" + AID + "')";
                }
                else
                {
                    query = "UPDATE Diagnosis SET Description='" + D + "',Appointment_ID='"+AID+"' where Diagnosis_id=" + txtD.Text;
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

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
         
            int id;
            if (!int.TryParse(txtD.Text, out id))
            {
                MessageBox.Show("Please select a Row from Diagnosis");
                return;

            }
            try
            {
                var query = "DELETE FROM Diagnosis WHERE Diagnosis_ID=" + txtD.Text;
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
        private void dgv2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.Reset();
            var rowIndex = e.RowIndex;
            var data = this.dgv2.Rows[rowIndex];
            var Appid = data.Cells[2].Value.ToString();
            var DID = data.Cells[0].Value.ToString();
            var Dis= data.Cells[1].Value.ToString();
            txtA.Text = Appid;
            txtD.Text = DID;
            txtDescription.Text= Dis;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtA.Text = txtD.Text = txtDescription.Text = txtP.Text = "";
        }
    }
}
