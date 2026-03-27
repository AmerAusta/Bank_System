using BusinessClientLayer;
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
    public partial class frmUpdateClient : Form
    {
        public frmUpdateClient()
        {
            InitializeComponent();
        }

        clsBusinessClientLayer Client=new clsBusinessClientLayer();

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
            return clsBusinessClientLayer.PhoneIsExsit(txtPhone.Text)&& (Client.Phone != txtPhone.Text);
        }

        private void _LoadData()
        {

            if (clsBusinessClientLayer.FindeClientByAccountNumber(txtAccountNumber.Text))
            {
                Client = clsBusinessClientLayer.GetClientInfoByAccountNumber(txtAccountNumber.Text);
                txtFirstName.Text = Client.FirstName;
                txtLastName.Text = Client.LastName;
                txtPhone.Text = Client.Phone;
                txtEmail.Text = Client.Email;
                txtAddress.Text = Client.Address;
                txtPassword.Text = Client.ClientPassword;
                dtpDateOfBirth.Value = Client.DateOfBirth;
            }
            else
            {
                MessageBox.Show("Account Is Not Existe.");
            }
        }

        private void _SetData()
        {
            Client.FirstName = txtFirstName.Text;
            Client.LastName = txtLastName.Text;
            Client.Phone = txtPhone.Text;
            Client.Email = txtEmail.Text;
            Client.Address = txtAddress.Text;
            Client.ClientPassword = txtPassword.Text;
            Client.DateOfBirth = dtpDateOfBirth.Value;
        }

        private void _Save()
        {

            _SetData();
            if(Client.Save())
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

    }
}
