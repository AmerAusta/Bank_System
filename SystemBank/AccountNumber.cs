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
    public partial class frmAccountNumber : Form
    {
        string Tag = "";
        clsBusinessUserLayer User;
        public frmAccountNumber(string tag,string UserName)
        {
            User= clsBusinessUserLayer.GetUserInfoByUserName(UserName);
            InitializeComponent();
            Tag = tag;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if(clsBusinessClientLayer.FindeClientByAccountNumber(txtAccountNumber.Text))
            {
                
                if (Tag=="Deposit")
                {                                  
                    frmDeposet frm = new frmDeposet(txtAccountNumber.Text,User.UserName);
                    frm.ShowDialog();
                }
                else if(Tag=="Withdraw")
                {
                    frmWithdraw frm = new frmWithdraw(txtAccountNumber.Text,User.UserName);
                    frm.ShowDialog();                   
                }
                else if (Tag == "Transfer")
                {
                    frmTransfer frm = new frmTransfer(txtAccountNumber.Text,User.UserName);
                    frm.ShowDialog();                   
                }
            }
            else
            {
                MessageBox.Show("Account Number Is not Found ", "Error");
            }
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
