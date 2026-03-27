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
    public partial class frmDeleteUser : Form
    {
        public frmDeleteUser()
        {
            InitializeComponent();
        }

        clsBusinessUserLayer User=new clsBusinessUserLayer();

        private void frmDeleteUser_Load(object sender, EventArgs e)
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
            lbUserName.Visible = true;
            lbFullName.Visible = true;
            lbPhone.Visible = true;
            lbPermissions.Visible = true;
        }

        private void Search(string UserName)
        {
            if (clsBusinessUserLayer.FindeUserByUserName(UserName))
            {
                User = clsBusinessUserLayer.GetUserInfoByUserName(UserName);
                lbUserName.Text = User.UserName;
                lbFullName.Text = User.FirstName + " " + User.LastName;
                lbPhone.Text = User.Phone;
                lbPermissions.Text = User.Permissions.ToString();
                btnDelete.Visible = true;
                ViewData();
            }
            else
            {
                MessageBox.Show("User Name Is Not Found.", "Erorr");
            }
        }

        private void Delete()
        {
            if (MessageBox.Show("Are Sure Delete!", "Delete User", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) ==DialogResult.OK)
            {
                if (clsBusinessUserLayer.DeleteUser(User.UserID, User.PeopleID))
                {
                    MessageBox.Show("Delete User Successfuly.", "Delete User");
                }
                else
                {
                    MessageBox.Show("Delete User Faild.", "Delete User");
                }
            }
            else
            {
                this.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Delete();
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search(txtUserName.Text);
        }
    }
}
