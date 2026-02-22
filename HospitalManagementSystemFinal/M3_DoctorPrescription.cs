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
    public partial class M3_DoctorPrescription : Form
    {
        public M3_DoctorPrescription()
        {
            InitializeComponent();
        }

        private void M3_DoctorPrescription_Load(object sender, EventArgs e)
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
                cmd.CommandText = "SELECT Doctorprescription.*,AppointmantInfo.PatientName,AppointmantInfo.Gender,AppointmantInfo.Age,MedicineInfo.MedicineName FROM Doctorprescription INNER JOIN AppointmantInfo ON AppointmantInfo.AppID = Doctorprescription.AppID INNER JOIN MedicineInfo ON MedicineInfo.MedicineID = Doctorprescription.MedicineID;select * from AppointmantInfo;select * from MedicineInfo;";


                DataSet ds = new DataSet();
                var adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);

                DataTable dt = ds.Tables[0];

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
                dataGridView1.ClearSelection();

                DataTable dt1 = ds.Tables[1];
                cmbname.DataSource = dt1;
                cmbname.ValueMember = "AppID";
                cmbname.DisplayMember = "PatientName";

                cmbgender.DataSource= dt1;
                cmbgender.DisplayMember = "Gender";

                cmbage.DataSource= dt1;
                cmbage.DisplayMember = "Age";

                DataTable dt2 = ds.Tables[2];
                cmbmedname.DataSource = dt2;
                cmbmedname.ValueMember = "MedicineID";
                cmbmedname.DisplayMember = "MedicineName";
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtuserid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                cmbname.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                cmbgender.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                cmbage.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                cmbmedname.Text= dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                cmbmedicaltest.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                richTextBox1.Text= dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.NewData();
        }

        private void NewData()
        {
            dataGridView1.ClearSelection();
            txtuserid.Text = "Auto Generated";
            cmbgender.Text = "";
            cmbage.Text = "";
            cmbmedname.Text = "";
            cmbname.Text = "";
            cmbmedicaltest.Text = "";
            richTextBox1.Text = "";


        }

        private void button2_Click(object sender, EventArgs e)
        {
            string patientid = txtuserid.Text;

            if (patientid == "Auto Generated")
            {
                MessageBox.Show("Please select a Row first");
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
                cmd.CommandText = $"delete  from Doctorprescription where PresID = {patientid}";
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

        private void button3_Click(object sender, EventArgs e)
        {
            this.LoadData();
            this.NewData();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string patientid = txtuserid.Text;
            string patientname = cmbname.SelectedValue.ToString();
            string gender = cmbgender.Text;
            string age = cmbage.Text;
            string medname = cmbmedname.SelectedValue.ToString();
            string medicaltest = cmbmedicaltest.Text;
            string description = richTextBox1.Text;


            string query = "";
            if (patientid == "Auto Generated")
            {
                query = $"insert into Doctorprescription values({patientname},'{medicaltest}','{gender}','{age}','{description}',{medname})";
            }
            else
            {
                query = $"UPDATE Doctorprescription SET AppID ={patientname},TestName ='{medicaltest}',Gender='{gender}',Age={age},Description='{description}',MedicineID= '{medname}' WHERE PresID = {patientid};";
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

        private void button4_Click(object sender, EventArgs e)
        {
            M3_Doctorform af = new M3_Doctorform();
            af.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
