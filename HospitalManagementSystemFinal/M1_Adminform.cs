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
    public partial class M1_Adminform : Form
    {
        public M1_Adminform()
        {
            InitializeComponent();
        }

        private void btnmanageuser_Click(object sender, EventArgs e)
        {
            M1_ManageUserform af = new M1_ManageUserform();
            af.Show();
            this.Hide();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            M1_LoginForm af = new M1_LoginForm();
            af.Show();
            this.Hide();
        }

     

        private void btnmanagedoctor_Click(object sender, EventArgs e)
        {
            M1_ManageDoctor af = new M1_ManageDoctor();
            af.Show();
            this.Hide();
        }
    }
}
