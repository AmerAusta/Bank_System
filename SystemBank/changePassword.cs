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
    public partial class frmchangePassword : Form
    {
        clsBusinessUserLayer User;
        public frmchangePassword(clsBusinessUserLayer User)
        {
            this.User = User;
            InitializeComponent();
        }

        private bool _ChickPassword()
        {
            if(User.UserPassword==txtCurrentPassword.Text)
            {
                if(txtConfirmNewPassword.Text==txtNewPassword.Text)
                {
                    User.UserPassword = txtNewPassword.Text;
                    User.Save();
                    return true;
                }
                else
                {
                    MessageBox.Show("Confirm New Password is Incorrent ", "Error");
                }
            }
            else
            {
                MessageBox.Show("Current Password is Incorrent ", "Error");
            }
            return false;
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            _ChickPassword();
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
