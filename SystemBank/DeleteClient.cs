using BusinessClientLayer;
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
    public partial class frmDeleteClient : Form
    {
        public frmDeleteClient()
        {
            InitializeComponent();
        }
        clsBusinessClientLayer Client=new clsBusinessClientLayer();
        private void frmDeleteClient_Load(object sender, EventArgs e)
        {
            this.Size = new Size(356, 229);
        }

        private void ViewData()
        {
            this.Size = new Size(356, 512);
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            lbAccountNumber.Visible = true;
            lbFullName.Visible = true;
            lbPhone.Visible = true; 
            lbAccountBalance.Visible = true;
        }

        private void Search(string AccountNumber)
        {
            if (clsBusinessClientLayer.FindeClientByAccountNumber(AccountNumber))
            {
                Client = clsBusinessClientLayer.GetClientInfoByAccountNumber(AccountNumber);
                lbAccountNumber.Text = Client.AccountNumber;
                lbFullName.Text = Client.FirstName +" "+ Client.LastName;
                lbPhone.Text = Client.Phone;
                lbAccountBalance.Text = Client.AccountBalance.ToString("N2");
                btnDelete.Visible = true;
                ViewData();
            }
            else
            {
                MessageBox.Show("Account Number Is Not Found.", "Erorr");
            }
        }

        private void Delete()
        {
            if (MessageBox.Show("Are Sure Delete!", "Delete Client", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                if (clsBusinessClientLayer.DeleteClient(Client.ClientID, Client.PeopleID))
                {
                    MessageBox.Show("Delete Client Successfuly.", "Delete Client");
                }
                else
                {
                    MessageBox.Show("Delete Client Faild.", "Delete Client");
                }
            }
            else
            {
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Search(txtAcountNumber.Text);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Delete();
            this.Close();
        }
    }
}
