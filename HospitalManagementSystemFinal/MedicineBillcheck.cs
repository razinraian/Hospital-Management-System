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
    public partial class MedicineBillcheck : Form
    {
        public MedicineBillcheck()
        {
            InitializeComponent();
        }

        private void MedicineBillcheck_Load(object sender, EventArgs e)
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
                cmd.CommandText = "select MedicinePayment.*,MedicineBill.Status from MedicinePayment inner join MedicineBill on MedicineBill.MedBillID=MedicinePayment.MedBillID;select * from MedicineBill";
                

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

        private void button1_Click(object sender, EventArgs e)
        {
            M4_Pharmacist af = new M4_Pharmacist();
            af.Show();
            this.Hide();
        }
    }
}
