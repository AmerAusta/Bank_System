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
    public partial class frmTransfer : Form
    {
        clsBusinessUserLayer User;
        clsBusinessClientLayer Client;
        clsBusinessClientLayer Client2;
        public frmTransfer(string AccountNumber,string UserName)
        {
            User=clsBusinessUserLayer.GetUserInfoByUserName(UserName);
            Client=clsBusinessClientLayer.GetClientInfoByAccountNumber(AccountNumber);
            InitializeComponent();
        }
        private void LoadData()
        {
            txtAmount.Controls[1].Text = "";
            lbFirstName.Text = Client.FirstName;
            lbPalance.Text = Client.AccountBalance.ToString();
            
        }

        private void SaveTransfer()
        {

            if ((float)txtAmount.Value > Client.AccountBalance)
            {

                MessageBox.Show("you don't enough money.", "Error");
                
            }
            else
            {
                if ((MessageBox.Show("Are Sure You Will Transfer " + txtAmount.Value.ToString() + " To " + lbAccounttoTransfer.Text,
                    "Transfer", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK))
                {
                    if (clsBusinessClientLayer.SetTransaction("Transfer", User.UserID, Client.AccountNumber, (float)txtAmount.Value, Client2.AccountNumber))
                    {
                        Client.AccountBalance -= (float)txtAmount.Value;
                        Client2.AccountBalance += (float)txtAmount.Value;
                        if (Client.Save() && Client2.Save())
                        {
                            MessageBox.Show("Transfer Succssefuly.", "Transfer");
                        }
                        else
                        {
                            MessageBox.Show("Transfer Faild.", "Transfer");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Transfer Faild.", "Transfer");
                }
            }
        }

        private void frmTransfer_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            lbAccounttoTransfer.Text = txtAccountNumber.Text;
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (clsBusinessClientLayer.FindeClientByAccountNumber(txtAccountNumber.Text))
            {
                Client2=clsBusinessClientLayer.GetClientInfoByAccountNumber(txtAccountNumber.Text);
                lbAccounttoTransfer.ForeColor = Color.Green;
            }
            else
            {
                lbAccounttoTransfer.ForeColor = Color.Red;
            }
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            SaveTransfer();
            this.Close();
        }

    }
}
