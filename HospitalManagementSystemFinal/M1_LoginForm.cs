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

namespace HospitalManagementSystemFinal
{
    public partial class M1_LoginForm : Form
    {
        public M1_LoginForm()
        {
            InitializeComponent();
        }

        private void passeye_MouseHover(object sender, EventArgs e)
        {
            txtpass.UseSystemPasswordChar = false;
        }

        private void passeye_MouseLeave(object sender, EventArgs e)
        {
            txtpass.UseSystemPasswordChar = true;
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string email = txtemail.Text;
            string password = txtpass.Text;


            try
            {
                var con = new SqlConnection();
                con.ConnectionString = ApplicationHelper.CS;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = $"select * from UserInfo where Email='{email}' and Password= '{password}' ";


                DataSet ds = new DataSet();
                var adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);

                DataTable dt = ds.Tables[0];
                con.Close();

                if (dt.Rows.Count != 1)
                {
                    MessageBox.Show("Invalid Email and Password","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return;
                }

                string name = dt.Rows[0]["FullName"].ToString();
                string usertype = dt.Rows[0]["Usertype"].ToString();
                MessageBox.Show("Welcome, " + name,"",MessageBoxButtons.OK,MessageBoxIcon.Information);

                if (usertype == "Admin")
                {
                    M1_Adminform af = new M1_Adminform();
                    af.Show();
                    this.Hide();
                }
                else if (usertype == "Patient")
                {
                    M2_Patientform af = new M2_Patientform();
                    af.Show();
                    this.Hide();
                }
                else if (usertype == "Doctor")
                {
                    M3_Doctorform af = new M3_Doctorform();
                    af.Show();
                    this.Hide();
                }

                else if (usertype == "Receptionist")
                {
                    M1_Receptionist af = new M1_Receptionist();
                    af.Show();
                    this.Hide();
                }

                else if (usertype == "Pharmacist")
                 {
                    M4_Pharmacist af = new M4_Pharmacist();
                    af.Show();
                    this.Hide();
                 }

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        
    }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtemail.Text = "";
            txtpass.Text = "";
        }

        private void btnregistration_Click(object sender, EventArgs e)
        {
            M1_Registration af = new M1_Registration();
            af.Show();
            this.Hide();
        }

        private void M1_LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
    }

