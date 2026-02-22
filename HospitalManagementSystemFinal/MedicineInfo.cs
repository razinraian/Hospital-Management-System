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
    public partial class MedicineInfo : Form
    {
        public MedicineInfo()
        {
            InitializeComponent();
        }

        private void MedicineInfo_Load(object sender, EventArgs e)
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
                cmd.CommandText = "select * from MedicineInfo";
                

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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtmedname.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtCatagory.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                txtBname.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtPrice.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                cmbstatus.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                rtxtDesc.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();

            }
        }

        private void NewData()
        {
            dataGridView1.ClearSelection();
            txtid.Text = "Auto Generated";
            txtmedname.Text = "";
            txtCatagory.Text = "";
            txtBname.Text = "";
            txtPrice.Text = "";
            cmbstatus.Text = "";
            rtxtDesc.Text = "";
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.NewData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string madicineid = txtid.Text;

            if (madicineid == "Auto Generated")
            {
                MessageBox.Show("Please select a Row first");
                return;
            }

            var result = MessageBox.Show("Are you sure?");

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
                cmd.CommandText = $"delete  from MedicineInfo where MedicineID = {madicineid}";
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

        private void button4_Click(object sender, EventArgs e)
        {
            string madicineid = txtid.Text;
            string madicinename = txtmedname.Text;
            string catagory = txtCatagory.Text;
            string brandname = txtBname.Text;
            string price = txtPrice.Text;
            string status = cmbstatus.Text;
            string description = rtxtDesc.Text;


            if (madicinename == "" || catagory == "" || price == "" || brandname == "" )
            {
                MessageBox.Show("Enter Medicineifo  at first");
                return;
            }




            string query = "";
            if (madicineid == "Auto Generated")
            {
                query = $"insert into MedicineInfo values('{madicinename}','{catagory}','{brandname}','{price}','{status}','{description}')";
            }
            else
            {
                query = $"UPDATE MedicineInfo SET MedicineName = '{madicinename}',Catagory = '{catagory}',BrandName = '{brandname}',Price = '{price}',Status = '{status}',Description = '{description}' WHERE MedicineID = {madicineid}"; 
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
            M4_Pharmacist af = new M4_Pharmacist();
            af.Show();
            this.Hide();
        }
    }
}
