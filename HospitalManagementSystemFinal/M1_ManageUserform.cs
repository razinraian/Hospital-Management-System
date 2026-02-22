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
    public partial class M1_ManageUserform : Form
    {
        public M1_ManageUserform()
        {
            InitializeComponent();
        }

        private void M1_ManageUserform_Load(object sender, EventArgs e)
        {
            this.LoadData();
        }

        private void LoadData()
        {
            try
            {

                var con = new SqlConnection();

                con.ConnectionString = ApplicationHelper.CS;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = "select * from UserInfo ";
                

                DataSet ds = new DataSet();
                var adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);

                DataTable dt = ds.Tables[0];

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
                dataGridView1.ClearSelection();

                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void NewData()
        {
            dataGridView1.ClearSelection();
            txtuserid.Text = "Auto Generated";
            txtfullname.Text = "";
            txtemail.Text = "";
            txtphno.Text = "";
            txtgender.Text = "";
            richTextBox1.Text = "";
            combousertype.Text = "";
            txtpass.Text = "";


        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            this.LoadData();
            this.NewData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtuserid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtfullname.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtemail.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtphno.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                txtgender.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                richTextBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
                combousertype.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
                txtdob.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[5].Value);
                txtpass.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();

            }
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            this.NewData();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            string userid = txtuserid.Text;

            if (userid == "Auto Generated")
            {
                MessageBox.Show("Please select a Row first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }


            try
            {
                var con = new SqlConnection();
                con.ConnectionString = ApplicationHelper.CS;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = $"delete  from UserInfo where UserID = {userid}";
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Deleted Successfully!", "Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.LoadData();
                this.NewData();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            M1_Adminform af = new M1_Adminform();
            af.Show();
            this.Hide();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {


            string userid = txtuserid.Text;
            string fullname = txtfullname.Text;
            string email = txtemail.Text;
            string pass = txtpass.Text;
            string phno = txtphno.Text;
            string gender = txtgender.Text;
            DateTime dob = txtdob.Value;
            string adress = richTextBox1.Text;
            string usertype = combousertype.Text;

            if (fullname == "" || email == "" || pass == "" || phno == "" || gender == "" || adress == "" || usertype == "")
            {
                MessageBox.Show("Enter your Information at first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }




            string query = "";
            if (userid == "Auto Generated")
            {
                query = $"insert into UserInfo values('{fullname}','{email}','{pass}','{phno}','{gender}','{dob}','{adress}','{usertype}')";
            }
            else
            {
                query = $"UPDATE UserInfo SET FullName ='{fullname}',Email = '{email}',Password = '{pass}',Phone_Number = '{phno}',Gender = '{gender}',DateofBirth = '{dob}',Adress = '{adress}',Usertype = '{usertype}'WHERE UserID = {userid};";
            }

            try
            {
                var con = new SqlConnection();
                con.ConnectionString = ApplicationHelper.CS;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = query;
                cmd.ExecuteNonQuery();
                
                MessageBox.Show("Successfully Updated!","Successfull",MessageBoxButtons.OK,MessageBoxIcon.Information);
                this.LoadData();
                this.NewData();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
