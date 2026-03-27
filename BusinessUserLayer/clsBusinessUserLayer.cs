using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using UserDataAccessLayer;
namespace BusinessUserLayer
{
    public enum enPermissions
    {
        eAll = -1, pAddClient = 1, pUpdateClient = 2, pDeleteClient = 4,
        pMangeUsers = 8, pTransactions = 16
    };
    public class clsBusinessUserLayer
    {
        enum enMode { AddNew = 0, Update = 1 }
        
        public int UserID { set; get; }
        public int PeopleID { set; get; }
        public string FirstName { set; get; }
        public string LastName { set; get; }
        public string UserName { set; get; }
        public int Permissions {  set; get; } 
        public string UserPassword { set; get; }
        public string Phone { set; get; }
        public string Email { set; get; }
        public string Address { set; get; }
        public DateTime DateOfBirth { set; get; }
        enMode Mode { set; get; }
        public enPermissions ePermissions { set; get; }
        

        private clsBusinessUserLayer(int UserID, int PeopleID, string FirstName, string LastName, string UserName, string UserPassword,
            int Permissions, string Phone, string Email, string Address, DateTime DateOfBirth)
        {
            this.UserID = UserID;
            this.PeopleID = PeopleID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.UserName = UserName;
            this.UserPassword = UserPassword;
            this.Permissions = Permissions;
            this.ePermissions = (enPermissions)Permissions;
            this.Phone = Phone;
            this.Email = Email;
            this.Address = Address;
            this.DateOfBirth = DateOfBirth;

            Mode = enMode.Update;
        }

        public clsBusinessUserLayer()
        {
            this.UserID = -1;
            this.PeopleID = -1;
            this.FirstName = "";
            this.LastName = "";
            this.UserName = "";
            this.UserPassword = "";
            this.Permissions = 0;
            this.ePermissions = (enPermissions)Permissions;
            this.Phone = "";
            this.Email = "";
            this.Address = "";
            this.DateOfBirth = DateTime.Now;

            Mode = enMode.AddNew;
        }

        private bool _AddNewUser()
        {
            
            this.PeopleID = clsUserDataAccessLayer.AddNewPeople(this.FirstName, this.LastName, this.DateOfBirth, this.Phone,
                this.Email, this.Address);
            this.UserID = clsUserDataAccessLayer.AddNewUser(this.PeopleID, this.UserName, this.UserPassword, this.Permissions);
                
            return (this.PeopleID != -1 && this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUserDataAccessLayer.UpdateUser(this.UserName, this.PeopleID, this.UserID, this.FirstName, this.LastName, this.DateOfBirth,
                this.Phone, this.Email, this.Address, this.UserPassword,this.Permissions);
        }

        public static bool CheckPermissins(clsBusinessUserLayer User, enPermissions Permissions)
        {
            if(User.ePermissions == enPermissions.eAll)
                return true;
            if((Permissions & User.ePermissions)==Permissions)
                return true;
            else
                return false;
        }

        public static int GetAllUsers()
        {
            return clsUserDataAccessLayer.GetAllUsers();
        }

        public static DataTable GetAllUsersInfo()
        {
            return clsUserDataAccessLayer.GetAllUsersInfo();
        }

        public static DataTable SearchUsersByUserName(string UserName)
        {
            return clsUserDataAccessLayer.SearchUsersByUserName(UserName);
        }

        public static clsBusinessUserLayer GetUserInfoByUserName(string UserName)
        {
            int UserID = -1, PeopleID = -1; int Permissions=0;
            string FirstName = "", LastName = "", Email = "", Phone = "", Address = "", UserPassword = "";
            DateTime DateOfBirth = DateTime.Today;
            if (clsUserDataAccessLayer.GetUserInfoByUserName(ref UserID, ref PeopleID, UserName, ref FirstName, ref LastName, ref Email, ref Phone,
              ref Address, ref Permissions, ref UserPassword, ref DateOfBirth))
            {
                return new clsBusinessUserLayer(UserID, PeopleID, FirstName, LastName, UserName,
                    UserPassword, Permissions, Phone, Email, Address, DateOfBirth); ;
            }
            else
            {
                return null;
            }
        }

        public static bool FindeUserByUserName(string UserName)
        {
            return clsUserDataAccessLayer.FindUserByUserName(UserName);
        }

        public static bool PhoneIsExsit(string Phone)
        {
            return clsUserDataAccessLayer.PhoneIsExiste(Phone);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateUser();
            }
            return false;
        }

        public static bool DeleteUser(int UserID, int PeopleID)
        {
            return (clsUserDataAccessLayer.DeleteUser(UserID) && clsUserDataAccessLayer.DeletePeople(PeopleID));
        }

        public static DataTable GetUserLoginLog()
        {
            return clsUserDataAccessLayer.GetUserLoginLog();
        }

        public static bool LogIn(string UserName, string Password)
        {
            return clsUserDataAccessLayer.LogIn(UserName, Password);
        }

        public static bool SetLogIn(int LogUserID)
        {
            return clsUserDataAccessLayer.SetLogin(LogUserID);
        }
    }
}
