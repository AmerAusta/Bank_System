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
    public partial class frmlogin : Form
    {
        bool ShowPassword = false;
        public frmlogin()
        {
            InitializeComponent();
        }

        private void _Login(string UserName,string Passowrd)
        {
            if (clsBusinessUserLayer.LogIn(UserName, Passowrd))
            {
                clsBusinessUserLayer User = clsBusinessUserLayer.GetUserInfoByUserName(UserName);
                if (clsBusinessUserLayer.SetLogIn(User.UserID))
                {
                    MainPage frm = new MainPage(User);
                    this.Hide();
                    frm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Login Faild", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("User Name Or Password is Incoorect.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            _Login(txtUserName.Text, txtPassword.Text);
        }

        private void PBHideShowPassword_Click(object sender, EventArgs e)
        {
            if (ShowPassword)
            {
                txtPassword.PasswordChar = '\0';
                PBHideShowPassword.Image = Properties.Resources.show; ;
                ShowPassword = false;
            }
            else
            {
                txtPassword.PasswordChar = '*';
                PBHideShowPassword.Image = Properties.Resources.hide;
                ShowPassword = true;
            }
        }

        private void btnSingUp_Click(object sender, EventArgs e)
        {
            frmAddNewUser frm = new frmAddNewUser("Login");
            frm.ShowDialog();
            _Login(frm.User.UserName, frm.User.UserPassword);
           
        }
    }
}
