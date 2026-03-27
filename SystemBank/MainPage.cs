using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using BusinessClientLayer;
using BusinessUserLayer;
using System.Globalization;
using System.Threading;
using BusinessCurrencyLayer;
namespace SystemBank
{
    public partial class MainPage : Form
    {

        clsBusinessUserLayer User;
        public MainPage(clsBusinessUserLayer UserLogin)
        {
            User = UserLogin;
            InitializeComponent();
        }
        
        clsCurrency FromCurrency= new clsCurrency();
        clsCurrency ToCurrency = new clsCurrency();

        enum enMode { Clients=0,Users=1}
        enMode Mode=enMode.Clients;

        private void _LoadMangeClientsOrUsers()
        {
            if(Mode==enMode.Clients)
            {
                dgvClientUser.DataSource = clsBusinessClientLayer.GetAllClientsInfo();
                lbSearchAcountOrUserName.Text = "Enter Acount Number :";

            }
            else if(Mode == enMode.Users)
            {
                dgvClientUser.DataSource = clsBusinessUserLayer.GetAllUsersInfo();
                lbSearchAcountOrUserName.Text = "Enter User Name :";
            }
        }

        private void _LoadClientInfo()
        {
            dgvClientInfo.DataSource = clsBusinessClientLayer.GetAllClientsInfo();
            dgvClientInfo.Columns["ClientID"].Visible = false;
            dgvClientInfo.Columns["LastName"].Visible = false;
            dgvClientInfo.Columns["Email"].Visible = false;
            dgvClientInfo.Columns["Phone"].Visible = false;
            dgvClientInfo.Columns["DateOfBirth"].Visible = false;
            dgvClientInfo.Columns["Address"].Visible = false;
            dgvClientInfo.Columns["ClientPassword"].Visible = false;
        }

        private void _SearchClientOrUsers()
        {
            if (Mode == enMode.Clients)
            {
                dgvClientUser.DataSource = clsBusinessClientLayer.SearchClientbyAcountNumber(txtSearchAcountOrUserName.Text);

            }
            else if (Mode == enMode.Users)
            {
                dgvClientUser.DataSource = clsBusinessUserLayer.SearchUsersByUserName(txtSearchAcountOrUserName.Text);
            }
        }

        private void _LoadCountryinComboBox()
        {
            DataTable dt = clsCurrency.GetAllCountry();
            foreach(DataRow dr in dt.Rows)
            {
                CBFromCurrency.Items.Add(dr["Country"]);
                CBToCurrency.Items.Add(dr["Country"]);
            }
            
        }

        private void _LoadTransactionLog()
        {
            dgvTransactionLog.DataSource = clsBusinessClientLayer.GetTransactionLog();
        }

        private void _LoadUserLoginLog()
        {
            dgvLoginLog.DataSource = clsBusinessUserLayer.GetUserLoginLog();
        }

        private void _LoadPermissions()
        {
            if (!clsBusinessUserLayer.CheckPermissins(User, enPermissions.pAddClient))
            {
                btnAddNew.Enabled = false;
                clientToolStripMenuItem.Enabled = false;
            }
            if (!clsBusinessUserLayer.CheckPermissins(User, enPermissions.pUpdateClient))
            {
                btnUpdate.Enabled = false;
                updateClientToolStripMenuItem.Enabled = false;
            }
            if (!clsBusinessUserLayer.CheckPermissins(User, enPermissions.pDeleteClient))
            {
                btnDelete.Enabled = false;
                deleteClientToolStripMenuItem.Enabled = false;
            }
            if (!clsBusinessUserLayer.CheckPermissins(User, enPermissions.pMangeUsers))
            {
                pbPermissionsReport.Visible = true;
                pbPermissionsReport.Dock= DockStyle.Fill;
                rbMangeUser.Enabled = false;
                userToolStripMenuItem.Enabled = false;
                updateUserToolStripMenuItem.Enabled = false;
                deleteUserToolStripMenuItem.Enabled = false;
                editPermissionsToolStripMenuItem.Enabled = false;
            }
            if (!clsBusinessUserLayer.CheckPermissins(User, enPermissions.pTransactions))
            {
                pbPermissonsTansaction.Visible = true;
                pbPermissonsTansaction.Dock= DockStyle.Fill;
                depositToolStripMenuItem.Enabled = false;
                withdrawToolStripMenuItem.Enabled = false;
                transferToolStripMenuItem.Enabled = false;
                overallFinancilReprotsToolStripMenuItem.Enabled = false;
            }

        }

        private void _LoadData()
        {
            lbWelcomUser.Text = "Welcom " + User.FirstName + " To Our Bank....";
            lbActiveClient.Text = clsBusinessClientLayer.GetActiveClients().ToString();
            lbRegisteredUser.Text = clsBusinessUserLayer.GetAllUsers().ToString();
            lbTotalAcountBalance.Text=clsBusinessClientLayer.GetTotalBalances().ToString("N2");
            txtAccountNumber.Text = "";
            txtSearchAcountOrUserName.Text = "";
            _LoadMangeClientsOrUsers();
            _LoadClientInfo();
            _LoadCountryinComboBox();
            _LoadTransactionLog();
            _LoadUserLoginLog();
            _LoadPermissions();
        }

        private void _SetCurrency()
        {
            FromCurrency = clsCurrency.GetCurrencyByCountryName(CBFromCurrency.Text);
            ToCurrency = clsCurrency.GetCurrencyByCountryName(CBToCurrency.Text);
        }

        private void _ConvertCurrecny()
        {
            if(CBFromCurrency.Text == "Select Country" || CBToCurrency.Text == "Select Country")
            {
                MessageBox.Show("Please Choise Country", "Erorr");
                return;
            }
            _SetCurrency();
            decimal Amount = txtAmountToConvert.Value;
            decimal CurrencyToDollar = Amount*FromCurrency.CurrencyAgainstTheDollar;
            decimal CurrencyFromDollar = CurrencyToDollar / ToCurrency.CurrencyAgainstTheDollar;

            lbAmountFromCurrency.Text=Amount.ToString()+" "+FromCurrency.CurrencyName;
            lbAmountToCurrency.Text=CurrencyFromDollar.ToString("N2")+" "+ToCurrency.CurrencyName;

            lbAmountFromCurrency.Visible=true;
            lbAmountToCurrency.Visible=true;
            lbEqaul.Visible=true;
        }

        private void _SawpCountry()
        {
            string swap=CBFromCurrency.Text;
            CBFromCurrency.Text=CBToCurrency.Text;
            CBToCurrency.Text = swap;
        }

        private void _RestCurrencyExchange()
        {
            txtAmountToConvert.Value = 0;
            CBFromCurrency.Text = "Select Country";
            CBToCurrency.Text = "Select Country";
            lbAmountToCurrency.Visible = false;
            lbEqaul.Visible = false;
            lbAmountFromCurrency.Visible = false;
        }

        private void _QuickDeposet(Button btn)
        {
            clsBusinessClientLayer Client;

            if (clsBusinessClientLayer.FindeClientByAccountNumber(txtAccountNumber.Text))
            {
                Client = clsBusinessClientLayer.GetClientInfoByAccountNumber(txtAccountNumber.Text);
                float Value = 0;
                float.TryParse(btn.Tag.ToString(), out Value);
                if (Value < Client.AccountBalance)
                {
                    if (clsBusinessClientLayer.SetTransaction("Quick Withdraw", User.UserID, txtAccountNumber.Text, Value, DBNull.Value.ToString()))
                    {
                       
                        Client.AccountBalance -= Value;
                        Client.Save();
                        MessageBox.Show("Quick Withdarw Succssefuly.", "Quick Withdarw");
                    }
                    else
                    {
                        MessageBox.Show("Quick Withdarw Faild.", "Quick Withdarw");
                    }
                }
                else
                {
                    MessageBox.Show("you don't have enuogh money", "Quick Withdarw");
                }
            }
            else
            {
                MessageBox.Show("The Client is not found.", "Error");
            }

            _LoadData();
        }

        private void _QuickTransaction(ToolStripMenuItem btn)
        {
            frmAccountNumber frm = new frmAccountNumber(btn.Tag.ToString(),User.UserName);
            frm.ShowDialog();
            _LoadData();
        }

        private void MainPage_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void rbMangeClient_CheckedChanged(object sender, EventArgs e)
        {
            Mode= enMode.Clients;
            _LoadMangeClientsOrUsers();
        }

        private void rbMangeUser_CheckedChanged(object sender, EventArgs e)
        {
            Mode = enMode.Users;
            _LoadMangeClientsOrUsers();
        }

        private void txtSearchAcountOrUserName_TextChanged(object sender, EventArgs e)
        {
            _SearchClientOrUsers();
        }

        private void txtAccountNumber_TextChanged(object sender, EventArgs e)
        {
            dgvClientInfo.DataSource = clsBusinessClientLayer.SearchClientbyAcountNumber(txtAccountNumber.Text);
            if (dgvClientInfo.SelectedRows.Count > 0)
            {
                dgvClientInfo.Columns["ClientID"].Visible = false;
                dgvClientInfo.Columns["LastName"].Visible = false;
                dgvClientInfo.Columns["Email"].Visible = false;
                dgvClientInfo.Columns["Phone"].Visible = false;
                dgvClientInfo.Columns["DateOfBirth"].Visible = false;
                dgvClientInfo.Columns["Address"].Visible = false;
                dgvClientInfo.Columns["ClientPassword"].Visible = false;
            }
            lbFoundNotFound.Text=txtAccountNumber.Text;
            if(clsBusinessClientLayer.FindeClientByAccountNumber(txtAccountNumber.Text))
            {
                lbFoundNotFound.ForeColor = Color.Green;
            }
            else
            {
                lbFoundNotFound.ForeColor = Color.Red;
            }
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            if (Mode == enMode.Clients)
            {

                Form frm = new frmAddNewClient();
                frm.ShowDialog();
                _LoadData();
            }
            else if (Mode == enMode.Users)
            {
                Form frm = new frmAddNewUser("User");
                frm.ShowDialog();
                _LoadData();
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (Mode == enMode.Clients)
            {
                Form frm = new frmUpdateClient();
                frm.ShowDialog();
                _LoadData();
            }
            else if (Mode == enMode.Users)
            {
                Form frm = new frmUpdateUser();
                frm.ShowDialog();
                _LoadData();
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (Mode == enMode.Clients)
            {
                Form frm = new frmDeleteClient();
                frm.ShowDialog();
                _LoadData();
            }
            else if (Mode == enMode.Users)
            {
                Form frm = new frmDeleteUser();
                frm.ShowDialog();
                _LoadData();
            }

        }

        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddNewUser("User");
            frm.ShowDialog();
            _LoadData();
        }

        private void clientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddNewClient();
            frm.ShowDialog();
            _LoadData();
        }

        private void deleteUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmDeleteUser();
            frm.ShowDialog();
            _LoadData();
        }

        private void deleteClientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmDeleteClient();
            frm.ShowDialog();
            _LoadData();
        }

        private void updateUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmUpdateUser();
            frm.ShowDialog();
            _LoadData();
        }

        private void updateClientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmUpdateClient();
            frm.ShowDialog();
            _LoadData();
        }

        private void editPermissionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPermissions frm =new frmPermissions(User.ePermissions);
            frm.ShowDialog();
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (clsBusinessClientLayer.FindeClientByAccountNumber(txtAccountNumber.Text))
            {
                frmWithdraw frm = new frmWithdraw(txtAccountNumber.Text,User.UserName);
                frm.ShowDialog();
                _LoadData();
            }
            else
            {
                MessageBox.Show("The Client is not found.", "Error");
            }
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            if (clsBusinessClientLayer.FindeClientByAccountNumber(txtAccountNumber.Text))
            {
                frmTransfer frm = new frmTransfer(txtAccountNumber.Text, User.UserName);
                frm.ShowDialog();
                _LoadData();
            }
            else
            {
                MessageBox.Show("The Client is not found.", "Error");
            }

        }

        private void btnDeposet_Click(object sender, EventArgs e)
        {
            if (clsBusinessClientLayer.FindeClientByAccountNumber(txtAccountNumber.Text))
            {
                frmDeposet frm = new frmDeposet(txtAccountNumber.Text, User.UserName);
                frm.ShowDialog();
                _LoadData();
            }
            else
            {
                MessageBox.Show("The Client is not found.", "Error");
            }
        }

        private void btnQuickDeposit_Click(object sender, EventArgs e)
        {
            _QuickDeposet((Button) sender);
            
        }

        private void QuickTransaction_Click(object sender, EventArgs e)
        {
            _QuickTransaction((ToolStripMenuItem) sender);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            _ConvertCurrecny();
        }

        private void pbSwap_Click(object sender, EventArgs e)
        {
            _SawpCountry();
        }

        private void btnRest_Click(object sender, EventArgs e)
        {
            _RestCurrencyExchange();
        }

        private void btnTransactionLog_Click(object sender, EventArgs e)
        {
            _LoadTransactionLog();
        }

        private void btnRefreshLoginLog_Click(object sender, EventArgs e)
        {
            _LoadUserLoginLog();
        }

        private void overallFinancilReprotsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOverallFinancilReports frm = new frmOverallFinancilReports();
            frm.ShowDialog();
        }

        private void deleteAcountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure Want Delete Account?", "DeleteAccount", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsBusinessUserLayer.DeleteUser(User.UserID, User.PeopleID))
                {
                    Application.Restart();
                }
                else 
                {
                    MessageBox.Show("Delete Faild.", "Delete Client");
                }
            }

        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmchangePassword frm = new frmchangePassword(User);
            frm.ShowDialog();
            _LoadData();
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void btnExite_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
