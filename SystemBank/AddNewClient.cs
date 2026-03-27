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
using BusinessClientLayer;
namespace SystemBank
{
    public partial class frmAddNewClient : Form
    {
        public frmAddNewClient()
        {
            InitializeComponent();
        }

        private bool ChickNull(TextBox txt)
        {
            return txt.Text == "";      
        }
      
        private bool ChickFindAccountNumber()
        {
            return clsBusinessClientLayer.FindeClientByAccountNumber(txtAcountNumber.Text);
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
            return clsBusinessClientLayer.PhoneIsExsit(txtPhone.Text);
        }

        private bool ChickAccountBalance()
        {
            return (float.Parse(txtAcountBalance.Text) < 0);
        }

        private void AddClient()
        {
            clsBusinessClientLayer Client = new clsBusinessClientLayer();
            Client.FirstName = txtFirstName.Text;
            Client.LastName = txtLastName.Text;
            Client.AccountNumber = txtAcountNumber.Text;
            Client.ClientPassword = txtPassword.Text;
            Client.AccountBalance = float.Parse(txtAcountBalance.Text);
            Client.Email = txtEmail.Text;
            Client.Phone = txtPhone.Text;
            Client.Address = txtAddress.Text;
            Client.DateOfBirth = dtpDateOfBirth.Value;

            if (Client.Save())
            {
                MessageBox.Show("Add Client Successed.","Add Client");

            }
            else
            {
                MessageBox.Show("Add Client Faild.", "Add Client");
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
            if (ChickFindAccountNumber())
            {
                errorProvider1.SetError(txtAcountNumber, "Client Was Add");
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
            if(!Regex.IsMatch(txtPhone.Text,@"^\d{10}$"))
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

        private void txtAcountBalance_Validating(object sender, CancelEventArgs e)
        {
            if (ChickNull((TextBox)sender))
            {

                errorProvider1.SetError((TextBox)sender, "Can not be null");
                e.Cancel = true;
                return;
            }
            if (ChickAccountBalance())
            {
                errorProvider1.SetError(txtAcountBalance, "The Account Balance Should be Bigger Than or Eqaule 0");
                e.Cancel = true;
                return;
            }
            else
            {
                errorProvider1.SetError((TextBox)sender, "");
            }
        }

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            AddClient();
        }

        
    }
}
