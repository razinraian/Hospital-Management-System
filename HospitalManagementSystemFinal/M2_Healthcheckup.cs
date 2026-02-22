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
    public partial class M2_Healthcheckup : Form
    {
        public M2_Healthcheckup()
        {
            InitializeComponent();
        }

        private void M2_Healthcheckup_Load(object sender, EventArgs e)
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
                

                DataSet ds = new DataSet();
                var adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);

                DataTable dt = ds.Tables[0];

                datagrid.AutoGenerateColumns = false;
                datagrid.DataSource = dt;
                datagrid.Refresh();
                datagrid.ClearSelection();

                DataTable dt1 = ds.Tables[1];
                cmbpcom.DataSource = dt1;
                cmbpcom.ValueMember = "PackageID";
                cmbpcom.DisplayMember = "PackageName";

                pccom.DataSource = dt1;
                pccom.DisplayMember = "PackageCost";
                cmd.CommandText = "select Healthcheckup.*,MedPackageTable.PackageName,MedPackageTable.PackageCost from Healthcheckup inner join MedPackageTable on MedPackageTable.PackageID=Healthcheckup.PackageID;select* from MedpackageTable";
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
                cmbgender.Text = datagrid.Rows[e.RowIndex].Cells[3].Value.ToString();
                txtage.Text = datagrid.Rows[e.RowIndex].Cells[4].Value.ToString();
                cmbpcom.Text = datagrid.Rows[e.RowIndex].Cells[5].Value.ToString();
                pccom.Text = datagrid.Rows[e.RowIndex].Cells[6].Value.ToString();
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
            cmbgender.Text = "";
            txtage.Text = "";
           

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string healthid = txtid.Text;

            if (healthid == "Auto Generated")
            {
                MessageBox.Show("Please select a Row first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                cmd.CommandText = $"delete  from Healthcheckup where HealthID = {healthid}";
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
            string healthid = txtid.Text;
            string patientname = txtname.Text;
            string email = txtmail.Text;
            string gender = cmbgender.Text;
            string age = txtage.Text;
            string packagename = cmbpcom.SelectedValue.ToString();
            string packagecost = pccom.SelectedValue.ToString();
            DateTime appointment = dateTimePicker1.Value;



            string query = "";
            if (healthid == "Auto Generated")
            {
                query = $"insert into Healthcheckup values({packagename},'{patientname}','{email}','{gender}','{age}','{appointment}')";
            }
            else
            {
                query = $"UPDATE Healthcheckup SET PackageID={packagename}, PatientName ='{patientname}',Email='{email}',Gender='{gender}',Age = '{age}',AppDate='{appointment}'  WHERE HealthID = {healthid};";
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

        private void button6_Click(object sender, EventArgs e)
        {
            M2_Patientform af  = new M2_Patientform();
            af.Show();
            this.Hide();
        }
    }
}
