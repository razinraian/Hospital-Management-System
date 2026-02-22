using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HospitalManagementSystemFinal
{
    public partial class M1_Receptionist : Form
    {
        public M1_Receptionist()
        {
            InitializeComponent();
        }

        private void btnmanagepatient_Click(object sender, EventArgs e)
        {
            M1_ManageBilling af = new M1_ManageBilling();
            af.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            M1_LoginForm af = new M1_LoginForm();
            af.Show();
            this.Hide();
        }

      

        private void button2_Click(object sender, EventArgs e)
        {
            M1_Patientbill af = new M1_Patientbill();
            af.Show();
            this.Hide();
        }
    }
}
