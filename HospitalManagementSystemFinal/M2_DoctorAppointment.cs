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
    public partial class M2_DoctorAppointment : Form
    {
        public M2_DoctorAppointment()
        {
            InitializeComponent();
        }

        private void M2_DoctorAppointment_Load(object sender, EventArgs e)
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
                cmd.CommandText = "select AppointmantInfo.*,DoctorInfo.DoctorName,DoctorInfo.Specialist from AppointmantInfo inner join DoctorInfo on DoctorInfo.DoctorID=AppointmantInfo.DoctorID;select* from DoctorInfo";
                

                DataSet ds = new DataSet();
                var adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);

                DataTable dt = ds.Tables[0];

                datagrid.AutoGenerateColumns = false;
                datagrid.DataSource = dt;
                datagrid.Refresh();
                datagrid.ClearSelection();

                DataTable dt1 = ds.Tables[1];
                Dcom.DataSource = dt1;
                Dcom.ValueMember = "DoctorID";
                Dcom.DisplayMember = "DoctorName";

                scom.DataSource = dt1;
                scom.DisplayMember = "Specialist";
                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void datagrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtid.Text = datagrid.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtname.Text = datagrid.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtmail.Text = datagrid.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtgender.Text = datagrid.Rows[e.RowIndex].Cells[3].Value.ToString();
                txtage.Text = datagrid.Rows[e.RowIndex].Cells[6].Value.ToString();
                Dcom.Text = datagrid.Rows[e.RowIndex].Cells[4].Value.ToString();
                scom.Text = datagrid.Rows[e.RowIndex].Cells[5].Value.ToString();
                dateTimePicker1.Text = datagrid.Rows[e.RowIndex].Cells[7].Value.ToString();


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.NewData();
        }

        private void NewData()
        {
            datagrid.ClearSelection();
            txtid.Text = "Auto Generated";
            txtname.Text = "";
            txtmail.Text = "";
            txtgender.Text = "";
            txtage.Text = "";
            Dcom.Text = "";
            scom.Text = "";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string patientid = txtid.Text;

            if (patientid == "Auto Generated")
            {
                MessageBox.Show("Please select a Row first","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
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
                cmd.CommandText = $"delete  from AppointmantInfo where AppID = {patientid}";
                cmd.ExecuteNonQuery();
                
                MessageBox.Show("Deleted Successfully!");
                this.LoadData();
                this.NewData();
                con.Close();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.LoadData();
            this.NewData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            string patientid = txtid.Text;
            string patientname = txtname.Text;
            string email = txtmail.Text;
            string gender = txtgender.Text;
            string age = txtage.Text;
            string doctorname = Dcom.SelectedValue.ToString();
            string speciality = scom.SelectedValue.ToString();
            DateTime appointment = dateTimePicker1.Value;

            if (patientname == "" || email == "" ||  age == "" || gender == "" )
            {
                MessageBox.Show("Enter your Information at first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            string query = "";
            if (patientid == "Auto Generated")
            {
                query = $"insert into AppointmantInfo values('{patientname}','{email}','{gender}','{age}',{doctorname},'{appointment}')";
            }
            else
            {
                query = $"UPDATE AppointmantInfo SET PatientName='{patientname}',Email='{email}',Gender='{gender}',Age = {age},DoctorID={doctorname} WHERE AppID = {patientid};";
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
                
                MessageBox.Show("Operation Successfull!");
                this.LoadData();
                this.NewData();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            M2_Patientform af = new M2_Patientform();
            af.Show();
            this.Hide();
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
