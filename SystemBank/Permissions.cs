using BusinessUserLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SystemBank
{
    public partial class frmPermissions : Form
    {
        int Permissions = 0;enPermissions enPermissions;
        public frmPermissions(enPermissions enPermissions)
        {
            this.enPermissions = enPermissions;
            InitializeComponent();
        }

        public int CalculatePermissions()
        {

            if (ckbAllPermissions.Checked)
            {
                Permissions = -1;
                return Permissions;
            }
            if (ckbAddClient.Checked)
            {
                Permissions += 1;
            }
            if (ckbUpdateClient.Checked)
            {
                Permissions += 2;
            }
            if (ckbDeleteClient.Checked)
            {
                Permissions += 4;
            }
            if (ckbMangeUsers.Checked)
            {
                Permissions += 8;
            }
            if (ckbTransactions.Checked)
            {
                Permissions += 16;
            }
            return Permissions;
        }

        public void VeiwPermissions(enPermissions Permissions)
        {
            //ckbAllPermissions.Checked = false;
            //ckbAddClient.Checked = false;
            //ckbUpdateClient.Checked = false;
            //ckbDeleteClient.Checked = false;
            //ckbMangeUsers.Checked = false;
            //ckbTransactions.Checked = false;


            if (Permissions == enPermissions.eAll)
            {
                ckbAllPermissions.Checked = true;
                return;
            }
            if ((Permissions & enPermissions.pAddClient) != 0)
                ckbAddClient.Checked = true;
            if ((Permissions & enPermissions.pUpdateClient) != 0)
                ckbUpdateClient.Checked = true;
            if ((Permissions & enPermissions.pDeleteClient) != 0)
                ckbDeleteClient.Checked = true;
            if ((Permissions & enPermissions.pMangeUsers) != 0)
                ckbMangeUsers.Checked = true;
            if ((Permissions & enPermissions.pTransactions) != 0)
                ckbTransactions.Checked = true;
        }

        private void frmPermissions_Load(object sender, EventArgs e)
        {
            VeiwPermissions(enPermissions);
        }
      
        private void ckbAllPermissions_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbAllPermissions.Checked)
            {
                ckbAddClient.Enabled = false;
                ckbUpdateClient.Enabled = false;
                ckbDeleteClient.Enabled = false;
                ckbMangeUsers.Enabled = false;
                ckbTransactions.Enabled = false;
            }
            else
            {
                ckbAddClient.Enabled = true;
                ckbUpdateClient.Enabled = true;
                ckbDeleteClient.Enabled = true;
                ckbMangeUsers.Enabled = true;
                ckbTransactions.Enabled = true;
            }
        }

        private void btnAddPermissions_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
