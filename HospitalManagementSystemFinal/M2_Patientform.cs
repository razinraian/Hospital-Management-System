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
    public partial class M2_Patientform : Form
    {
        public M2_Patientform()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            M2_DoctorAppointment af = new M2_DoctorAppointment();
            af.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            M2_Healthcheckup af = new M2_Healthcheckup();
            af.Show();
            this.Hide();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            M1_LoginForm af = new M1_LoginForm();
            af.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            M3_PatientBill af = new M3_PatientBill();
            af.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            M3_MedicineBill af = new M3_MedicineBill();
            af.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            M2_Specialist af = new M2_Specialist();
            af.Show();
            this.Hide();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
