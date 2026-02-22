using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HospitalManagementSystemFinal
{
    public partial class PrescribedMedicine : Form
    {
        public PrescribedMedicine()
        {
            InitializeComponent();
        }

        private void PrescribedMedicine_Load(object sender, EventArgs e)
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

                dataGridView2.AutoGenerateColumns = false;
                dataGridView2.DataSource = dt;
                dataGridView2.Refresh();
                dataGridView2.ClearSelection();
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
                cmd.CommandText = "select MedicineBill.*,MedicineInfo.MedicineName,MedicineInfo.Price  from MedicineBill inner join MedicineInfo on MedicineInfo.MedicineID=MedicineBill.MedicineID;select * from MedicineInfo;";
                

                DataSet ds = new DataSet();
                var adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);

                DataTable dt = ds.Tables[0];

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
                dataGridView1.ClearSelection();




                DataTable dt1 = ds.Tables[1];
                cmbmedname.DataSource = dt1;
                cmbmedname.ValueMember = "MedicineID";
                cmbmedname.DisplayMember = "MedicineName";

                cmbmedprice.DataSource = dt1;
                cmbmedprice.DisplayMember = "Price";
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
                txtbillid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                cmbmedname.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                cmbmedprice.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                cmbmedstatus.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();

            }
        }

        private void NewData()
        {
            dataGridView1.ClearSelection();
            txtbillid.Text = "Auto Generated";
            cmbmedname.Text = "";
            cmbmedprice.Text = "";
            cmbmedstatus.SelectedIndex = 0;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.NewData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string billid = txtbillid.Text;

            if (billid == "Auto Generated")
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
                cmd.CommandText = $"delete  from MedicineBill where MedBillID = {billid}";
                cmd.ExecuteNonQuery();
                
                MessageBox.Show("Deleted Successfully!");
                this.LoadData2();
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
            this.LoadData2();
            this.NewData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string billid = txtbillid.Text;
            string medicinename = cmbmedname.SelectedValue.ToString();
            string price = cmbmedprice.SelectedValue.ToString();
            string status = cmbmedstatus.Text;




            string query = "";
            if (billid == "Auto Generated")
            {
                query = $"insert into MedicineBill values({medicinename},'{status}')";
            }
            else
            {
                query = $"UPDATE MedicineBill SET MedicineID={medicinename},Status='{status}' WHERE MedBillID = {billid};";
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
                this.LoadData2();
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
            M4_Pharmacist af = new M4_Pharmacist();
            af.Show();
            this.Hide();
        }
    }
}
