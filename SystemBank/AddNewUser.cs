using BusinessUserLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace SystemBank
{
    public partial class frmAddNewUser : Form
    {
        string Permissions;
        public frmAddNewUser(string Permissions)
        {
            this.Permissions = Permissions;
            User.Permissions = 0;
            InitializeComponent();
        }

        private void frmAddNewUser_Load(object sender, EventArgs e)
        {
            if (Permissions == "Login")
            {
                btnPermissions.Visible = false;
            }
        }

        public clsBusinessUserLayer User = new clsBusinessUserLayer();

        private bool ChickNull(TextBox txt)
        {
            return txt.Text == "";
        }

        private bool ChickFindUserName()
        {
            return clsBusinessUserLayer.FindeUserByUserName(txtUserName.Text);
        }

        private bool ChickPhone()
        {
            if ((txtPhone.Text.Length < 10 || txtPhone.Text.Length > 10) || txtPhone.Text.Contains(" "))
                return true;
            else
                return false;
        }

        private bool ChickEmail()
        {
            if (!(txtEmail.Text.ToLower().Contains("@gmail.com")))
                return true;
            else
                return false;

        }

        private bool ChickPhoneIsExist()
        {
            return clsBusinessUserLayer.PhoneIsExsit(txtPhone.Text);
        }

        private void btnPermissions_Click(object sender, EventArgs e)
        {
            frmPermissions frm =new frmPermissions(User.ePermissions);
            frm.ShowDialog();
            User.Permissions=frm.CalculatePermissions();
        }

        private void AddUser()
        {
            
            User.FirstName = txtFirstName.Text;
            User.LastName = txtLastName.Text;
            User.UserName = txtUserName.Text;
            User.UserPassword = txtPassword.Text;
            User.Email = txtEmail.Text;
            User.Phone = txtPhone.Text;

            if (User.Save())
            {
                MessageBox.Show("Add User Successed.", "Add User");

            }
            else
            {
                MessageBox.Show("Add User Faild.", "Add User");
            }

        }

        private void txt_Validating(object sender, CancelEventArgs e)
        {
            if (ChickNull((TextBox)sender))
            {
                errorProvider1.SetError((TextBox)sender, "Can not be null");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError((TextBox)sender, "");
            }



        }

        private void txtAcountNumber_Validating(object sender, CancelEventArgs e)
        {
            if (ChickNull((TextBox)sender))
            {

                errorProvider1.SetError((TextBox)sender, "Can not be null");
                e.Cancel = true;
                return;
            }
            if (ChickFindUserName())
            {
                errorProvider1.SetError(txtUserName, "User Was Add");
                e.Cancel = true;
                return;
            }
            else
            {
                errorProvider1.SetError((TextBox)sender, "");
            }

        }

        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (ChickNull((TextBox)sender))
            {

                errorProvider1.SetError((TextBox)sender, "Can not be null");
                e.Cancel = true;
                return;
            }
            if (ChickPhone())
            {
                errorProvider1.SetError(txtPhone, "The Number Of Phone is erorr");
                e.Cancel = true;
                return;
            }
            if (ChickPhoneIsExist())
            {
                errorProvider1.SetError(txtPhone, "The Number Of Phone is Already Exist ");
                e.Cancel = true;
                return;
            }
            if (!Regex.IsMatch(txtPhone.Text, @"^\d{10}$"))
            {
                errorProvider1.SetError(txtPhone, "The Number Of Phone Should be a Number ");
                e.Cancel = true;
                return;
            }
            else
            {
                errorProvider1.SetError((TextBox)sender, "");
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (ChickNull((TextBox)sender))
            {

                errorProvider1.SetError((TextBox)sender, "Can not be null");
                e.Cancel = true;
                return;
            }
            if (ChickEmail())
            {
                errorProvider1.SetError(txtEmail, "The Email Shoulde have @gmail.com");
                e.Cancel = true;
                return;
            }
            else
            {
                errorProvider1.SetError((TextBox)sender, "");
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            AddUser();
            this.Close();
        }


    }
}
