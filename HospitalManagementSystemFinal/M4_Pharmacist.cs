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
    public partial class M4_Pharmacist : Form
    {
        public M4_Pharmacist()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MedicineInfo af = new MedicineInfo();
            af.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            PrescribedMedicine af = new PrescribedMedicine();
            af.Show();
            this.Hide();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            M1_LoginForm af = new M1_LoginForm();
            af.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MedicineBillcheck af = new MedicineBillcheck();
            af.Show();
            this.Hide();
        }
    }
}
