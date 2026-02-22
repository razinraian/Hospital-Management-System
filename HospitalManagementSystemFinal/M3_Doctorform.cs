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
    public partial class M3_Doctorform : Form
    {
        public M3_Doctorform()
        {
            InitializeComponent();
        }

        private void btnprescription_Click(object sender, EventArgs e)
        {
            M3_DoctorPrescription af = new M3_DoctorPrescription();
            af.Show();
            this.Hide();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            M1_LoginForm af = new M1_LoginForm();
            af.Show();
            this.Hide();
        }
    }
}
