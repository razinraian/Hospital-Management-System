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
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace HospitalManagementSystemFinal
{
    public partial class M1_ManageBilling : Form
    {
        public M1_ManageBilling()
        {
            InitializeComponent();
        }

        private void M1_ManageBilling_Load(object sender, EventArgs e)
        {
            this.LoadData1();
            this.LoadData2();
        }
        private void LoadData1()
        {
            try
            {
                var con = new SqlConnection();
                con.ConnectionString = ApplicationHelper.CS;
                con.Open();
               
                
                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = "SELECT Doctorprescription.*,AppointmantInfo.PatientName,AppointmantInfo.Gender,AppointmantInfo.Age,MedicineInfo.MedicineName FROM Doctorprescription INNER JOIN AppointmantInfo ON AppointmantInfo.AppID = Doctorprescription.AppID INNER JOIN MedicineInfo ON MedicineInfo.MedicineID = Doctorprescription.MedicineID;select * from AppointmantInfo;select * from MedicineInfo;";
                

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

       
            private void LoadData2()
        { 
            try
            {
                var con = new SqlConnection();
                con.ConnectionString = ApplicationHelper.CS;
                con.Open();

                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = "select BillTable.*,AppointmantInfo.PatientName,MedicalTest.TestName,MedicalTest.Ammount from BillTable inner join AppointmantInfo on AppointmantInfo.AppID=BillTable.AppID inner join MedicalTest on MedicalTest.TestID=BillTable.TestID;select * from AppointmantInfo;select * from MedicalTest";
                

                DataSet ds = new DataSet();
                var adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);

                DataTable dt = ds.Tables[0];

                dataGridView2.AutoGenerateColumns = false;
                dataGridView2.DataSource = dt;
                dataGridView2.Refresh();
                dataGridView2.ClearSelection();




                 DataTable dt1 = ds.Tables[1];
                 cmbpatientname.DataSource = dt1;
                 cmbpatientname.ValueMember = "AppID";
                 cmbpatientname.DisplayMember = "PatientName";

                 DataTable dt2 = ds.Tables[2];
                 cmbtestname.DataSource = dt2;
                 cmbtestname.ValueMember = "TestID";
                cmbtestname.DisplayMember = "TestName";

                cmbammount.DataSource = dt2;
                cmbammount.DisplayMember = "Ammount";
                con.Close();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtbillid.Text = dataGridView2.Rows[e.RowIndex].Cells[0].Value.ToString();
                cmbpatientname.Text = dataGridView2.Rows[e.RowIndex].Cells[1].Value.ToString();
                cmbtestname.Text = dataGridView2.Rows[e.RowIndex].Cells[2].Value.ToString();
                cmbammount.Text = dataGridView2.Rows[e.RowIndex].Cells[3].Value.ToString();
                cmbstatus.Text = dataGridView2.Rows[e.RowIndex].Cells[4].Value.ToString();



            }
        }

        private void NewData()
        {
            dataGridView2.ClearSelection();
            txtbillid.Text = "Auto Generated";
            cmbstatus.SelectedIndex = 0;


        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            this.NewData();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            string billid = txtbillid.Text;

            if (billid == "Auto Generated")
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
                cmd.CommandText = $"delete  from BillTable where BillID = {billid}";
                cmd.ExecuteNonQuery();
                
                MessageBox.Show("Deleted Successfully!","Confirmed",MessageBoxButtons.OK,MessageBoxIcon.Information);
                this.LoadData2();
                this.NewData();
                con.Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            this.LoadData2();
            this.LoadData1();
            this.NewData();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            string billid = txtbillid.Text;
            string patientname = cmbpatientname.SelectedValue.ToString();
            string testname = cmbtestname.SelectedValue.ToString();
            string ammount = cmbammount.SelectedValue.ToString();
            string status = cmbstatus.Text;


            string query = "";
            if (billid == "Auto Generated")
            {
                query = $"insert into BillTable values({patientname},{testname},'{status}')";
            }
            else
            {
                query = $"UPDATE BillTable SET AppID={patientname},TestID={testname},Status='{status}' WHERE BillID = {billid};";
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
                
                MessageBox.Show("Successfully Updated!","Confirmed",MessageBoxButtons.OK,MessageBoxIcon.Information);
                this.LoadData2();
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
            M1_Receptionist af = new M1_Receptionist();
            af.Show();
            this.Hide();
        }
    }
}
