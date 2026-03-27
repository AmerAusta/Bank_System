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
    public partial class frmDeposet : Form
    {
        clsBusinessUserLayer User;
        clsBusinessClientLayer Client;
        public frmDeposet(string AccountNumber,string UserName)
        {
            User=clsBusinessUserLayer.GetUserInfoByUserName(UserName);
            Client= clsBusinessClientLayer.GetClientInfoByAccountNumber(AccountNumber);
            InitializeComponent();
        }

        private void LoadData()
        {
            txtAmount.Controls[1].Text = "";
            lbFirstName.Text = Client.FirstName;
            lbPalance.Text = Client.AccountBalance.ToString();
            txtAmount.Maximum = 100000000;
        }

        private void Save()
        {
            if ((float)txtAmount.Value <0)
            {

                txtAmount.Value = 0;
            }

            if ((MessageBox.Show("Are Sure You Will Deposit " + txtAmount.Value.ToString(), " Deposit", MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning) == DialogResult.OK))
            {
                if (clsBusinessClientLayer.SetTransaction("Deposit", User.UserID, Client.AccountNumber, (float)txtAmount.Value, DBNull.Value.ToString()))
                {
                    Client.AccountBalance += (float)txtAmount.Value;
                    if (Client.Save())
                    {
                        MessageBox.Show("Deposit Succssefuly.", "Deposit");
                    }
                    else
                    {
                        MessageBox.Show("Deposit Faild.", "Deposit");
                    }
                }
                else
                {
                    MessageBox.Show("Deposit Faild.", "Deposit");
                }
            }
        }

        private void frmDeposet_Load(object sender, EventArgs e)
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
