using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace HospitalManagementSystemFinal
{
    public partial class M1_Registration : Form
    {
        public M1_Registration()
        {
            InitializeComponent();
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
            string name = txtname.Text;

            if (name == "" )
            {
                MessageBox.Show("Enter Your name first ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtname.Focus();
                return;
            }

            string password = txtpass.Text;


            if (password == "")
            {
                MessageBox.Show("Invalid Password", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                txtpass.Focus();
                return;
            }

            string cpassword = txtcpass.Text;

            if (cpassword == "")
            {
                MessageBox.Show("Invalid confirm password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtcpass.Focus();
                return;
            }

            if (password != cpassword)
            {
                MessageBox.Show("Password Does not Match", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Atleast 8 Character", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtpass.Focus();
                return;
            }

            string gender = "";
            if (radiomale.Checked == true)
            {
                gender = "Male";
            }
            else if (radiofemale.Checked == true)
            {
                gender = "Female";
            }

            if (gender == "")
            {
                MessageBox.Show("Invalid Gender", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            DateTime dob;
            try
            {
                dob = Convert.ToDateTime(dateTimePicker1.Text);
                var age = (DateTime.Now - dob).TotalDays / 365;
                
                if (age < 14)
                {
                    MessageBox.Show("Age Limit 14 avobe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dateTimePicker1.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid Date&Time", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dateTimePicker1.Focus();
                return;
            }

            if (combotype == null)
            {
                MessageBox.Show("Invalid Usertype", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                combotype.Focus();
                return;
            }

            string usertype = combotype.SelectedItem.ToString();

            string email = txtemail.Text;

            if (email == "" || email.Contains("@") == false || email.Contains(".") == false)
            {
                MessageBox.Show("Invalid Email", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtemail.Focus();
                return;
            }

            string adress = richTextBox1.Text;

           
            string phno = txtphno.Text;

            try
            {
                var con = new SqlConnection();
                con.ConnectionString = ApplicationHelper.CS;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = $"insert into UserInfo values('{name}','{email}','{password}','{phno}','{gender}','{dob}','{adress}','{usertype}')";
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Succesfull Updated","Confirmed",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

      

        private void btnback_Click(object sender, EventArgs e)
        {
            M1_LoginForm af = new M1_LoginForm();
            af.Show();
            this.Hide();

        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtname.Text = "";
            txtpass.Text = "";
            txtcpass.Text = "";
            txtphno.Text = "";
            txtemail.Text = "";
            richTextBox1.Text = "";
            combotype.SelectedIndex = 0;
            radiomale.Checked = false;
            radiofemale.Checked = false;
            richTextBox1.Text = "";
         
        }

       
    }
}
