using BusinessClientLayer;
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
    public partial class frmWithdraw : Form
    {
        clsBusinessClientLayer Client;
        clsBusinessUserLayer User;
        public frmWithdraw(string AccountNumber,string UserName)
        {
            Client=clsBusinessClientLayer.GetClientInfoByAccountNumber(AccountNumber);
            User =clsBusinessUserLayer.GetUserInfoByUserName(UserName);
            InitializeComponent();
        }

        private void LoadData()
        {
            txtAmount.Controls[1].Text = "";
            lbFirstName.Text = Client.FirstName;
            lbPalance.Text=Client.AccountBalance.ToString();
            txtAmount.Maximum = (decimal)Client.AccountBalance;
        }

        private void Save()
        {
            if((float)txtAmount.Value>Client.AccountBalance)
            {

                 txtAmount.Value=(decimal)Client.AccountBalance;
            }

            if((MessageBox.Show("Are Sure You Will Withdraw "+txtAmount.Value.ToString(),"Withdraw",MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning)==DialogResult.OK))
            {
                if (clsBusinessClientLayer.SetTransaction("Withdraw", User.UserID, Client.AccountNumber, (float)txtAmount.Value,DBNull.Value.ToString()))
                {
                    Client.AccountBalance -= (float)txtAmount.Value;
                    if (Client.Save())
                    {

                        MessageBox.Show("Withdraw Succssefuly.", "Withdraw");
                    }
                    else
                    {
                        MessageBox.Show("Withdraw Faild.", "Withdraw");
                    }
                }
                else
                {
                    MessageBox.Show("Withdraw Faild.", "Withdraw");
                }
            }
        }

        private void frmWithdraw_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            Save();
            this.Close();
        }
    }
}
