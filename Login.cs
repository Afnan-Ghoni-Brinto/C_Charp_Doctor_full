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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email =txtEmail.Text;
            string password =txtPassword.Text;
                /*if (string.IsNullOrWhiteSpace(email))
                { MessageBox.Show("Error: Insert Email;");}
                if (string.IsNullOrWhiteSpace(password))
                { MessageBox.Show("Error: Insert password;");}*/


            var query = "select * from Users where Email='" + email +"'And Password='"+password+"'";
            var result = DbAccessHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
            if (result.Data.Rows.Count !=1)
            {
                MessageBox.Show("Invalid Email or Password");
                return;
            }
                var form=new Home();
            form.Show();
            this.Hide();
           
        }

        
    }
}
