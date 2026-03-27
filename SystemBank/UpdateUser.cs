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
    public partial class frmUpdateUser : Form
    {
        public frmUpdateUser()
        {
            InitializeComponent();
        }

        clsBusinessUserLayer User = new clsBusinessUserLayer();

        private bool ChickNull(TextBox txt)
        {
            return txt.Text == "";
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
            return clsBusinessUserLayer.PhoneIsExsit(txtPhone.Text)&&(User.Phone!=txtPhone.Text);
        }

        private void _LoadData()
        {

            if (clsBusinessUserLayer.FindeUserByUserName(txtUserName.Text))
            {
                User = clsBusinessUserLayer.GetUserInfoByUserName(txtUserName.Text);
                txtFirstName.Text = User.FirstName;
                txtLastName.Text = User.LastName;
                txtPhone.Text = User.Phone;
                txtEmail.Text = User.Email;
                txtPassword.Text = User.UserPassword;
                
                
            }
            else
            {
                MessageBox.Show("Account Is Not Existe.");
            }
        }

        private void _SetData()
        {
            User.FirstName = txtFirstName.Text;
            User.LastName = txtLastName.Text;
            User.Phone = txtPhone.Text;
            User.Email = txtEmail.Text;            
            User.UserPassword = txtPassword.Text;
        }

        private void _Save()
        {

            _SetData();
            if (User.Save())
            {
                MessageBox.Show("Update Client Successfuly.", "Update");
            }
            else
            {
                MessageBox.Show("Update Client Faild.", "Update");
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            _Save();
            this.Close();
        }

        private void btnPermissions_Click(object sender, EventArgs e)
        {
            frmPermissions frm = new frmPermissions(User.ePermissions);
            frm.ShowDialog();
            User.Permissions=frm.CalculatePermissions();
        }


    }
}
