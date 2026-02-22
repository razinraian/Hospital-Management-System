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
    public partial class M3_MedicineBill : Form
    {
        public M3_MedicineBill()
        {
            InitializeComponent();
        }

        private void M3_MedicineBill_Load(object sender, EventArgs e)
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
                cmd.CommandText = "select MedicineBill.*,MedicineInfo.MedicineName,MedicineInfo.Price  from MedicineBill inner join MedicineInfo on MedicineInfo.MedicineID=MedicineBill.MedicineID;select * from MedicineInfo;";
                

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
                cmd.CommandText = "select MedicinePayment.*,MedicineBill.Status from MedicinePayment inner join MedicineBill on MedicineBill.MedBillID=MedicinePayment.MedBillID;select * from MedicineBill";
                

                DataSet ds = new DataSet();
                var adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);

                DataTable dt = ds.Tables[0];

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
                dataGridView1.ClearSelection();




                DataTable dt1 = ds.Tables[1];
                combill.DataSource = dt1;
                combill.ValueMember = "MedBillID";
                combill.DisplayMember = "MedBillID";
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
                txtid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                combill.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtammount.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();


            }
        }
        private void NewData()
        {
            dataGridView1.ClearSelection();
            txtid.Text = "Auto Generated";
            combill.SelectedIndex = 0;
            txtammount.Text = "";


        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.NewData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string billid = txtid.Text;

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
                cmd.CommandText = $"delete  from MedicinePayment where MedPaymentID = {billid}";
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
            M2_Patientform af = new M2_Patientform();
            af.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.LoadData1();
            this.LoadData2();
            this.NewData();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            string paymentid = txtid.Text;
            string billid = combill.SelectedValue.ToString();
            string ammount = txtammount.Text;




            string query = "";
            if (paymentid == "Auto Generated")
            {
                query = $"insert into MedicinePayment values({billid},'{ammount}')";
            }
            else
            {
                query = $"UPDATE MedicinePayment SET MedBillID={billid},Ammount='{ammount}';";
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
    }
}
