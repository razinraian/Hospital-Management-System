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
    public partial class M1_ManageDoctor : Form
    {
        public M1_ManageDoctor()
        {
            InitializeComponent();
        }

        private void M1_ManageDoctor_Load(object sender, EventArgs e)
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
                cmd.CommandText = "select * from DoctorInfo ";
                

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
            txtdoctorid.Text = "Auto Generated";
            txtdoctorname.Text = "";
            txtspecialist.Text = "";
            txtqualificaltion.Text = "";
            txtvisitfee.Text = "";
            cmbschdule.Text = "";
        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            this.LoadData();
            this.NewData();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            this.NewData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtdoctorid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtdoctorname.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtspecialist.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtqualificaltion.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                cmbschdule.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                txtvisitfee.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
               

            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            string doctorid = txtdoctorid.Text;

            if (doctorid == "Auto Generated")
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
                cmd.CommandText = $"delete  from DoctorInfo where DoctorID = {doctorid}  ";
                cmd.ExecuteNonQuery();
                
                MessageBox.Show("Deleted Successfully!", "Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.LoadData();
                this.NewData();
                con.Close();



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
            string doctorid = txtdoctorid.Text;
            string doctorname = txtdoctorname.Text;
            string specialist = txtspecialist.Text;
            string qualification = txtqualificaltion.Text;
            string schedule= cmbschdule.Text;
            string visitfee = txtvisitfee.Text;

            

            if (doctorid == "" || doctorname == "" || specialist == "" || qualification == "" || schedule == "" || visitfee == "" )
            {
                MessageBox.Show("Enter Doctor's Information at first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }




            string query = "";
            if (doctorid == "Auto Generated")
            {
                query = $"insert into DoctorInfo values('{doctorname}','{specialist}','{qualification}','{schedule}','{visitfee}')";
            }
            else
            {
                query = $"UPDATE DoctorInfo SET DoctorName ='{doctorname}',Specialist = '{specialist}',Qualification = '{qualification}',Schedule = '{schedule}',Visit_fee = '{visitfee}' WHERE DoctorID = {doctorid};";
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
                
                MessageBox.Show("Updated Successfully!","Confirmed",MessageBoxButtons.OK,MessageBoxIcon.Information);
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
