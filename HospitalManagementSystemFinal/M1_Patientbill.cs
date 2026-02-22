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
    public partial class M1_Patientbill : Form
    {
        public M1_Patientbill()
        {
            InitializeComponent();
        }

        private void M1_Patientbill_Load(object sender, EventArgs e)
        {
            this.LoadData2();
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
                cmd.CommandText = "SELECT PatientPayment.*, BillTable.Status FROM PatientPayment INNER JOIN BillTable ON BillTable.BillID = PatientPayment.BillID;select * from BillTable";
                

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

        private void btnback_Click(object sender, EventArgs e)
        {
            M1_Receptionist af = new M1_Receptionist();
            af.Show();
            this.Hide();
        }
    }
}
