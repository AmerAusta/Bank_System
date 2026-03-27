using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ClientDataAccessLayer;

namespace BusinessClientLayer
{
    public class clsBusinessClientLayer
    {
        enum enMode {AddNew=0 ,Update=1}
        public int ClientID { set; get; }
        public int PeopleID {  set; get; }
        public string FirstName { set; get; }
        public string LastName { set; get; }
        public string AccountNumber { set; get; }
        public string ClientPassword { set; get; }
        public float AccountBalance { set; get; }
        public string Phone { set; get; }
        public string Email { set; get; }
        public string Address { set; get; }
        public DateTime DateOfBirth { set; get; }
        enMode Mode { set; get; }

        private clsBusinessClientLayer(int ClientID,int PeopleID,string FirstName,string LastName,string AccountNumber,string ClientPassword,
            float AccountBalance,string Phone,string Email,string Address,DateTime DateOfBirth)
        {
            this.ClientID = ClientID;
            this.PeopleID = PeopleID;
            this.FirstName= FirstName;
            this.LastName= LastName;
            this.AccountNumber = AccountNumber;
            this.ClientPassword = ClientPassword;
            this.AccountBalance = AccountBalance;
            this.Phone = Phone;
            this.Email= Email;
            this.Address = Address;
            this.DateOfBirth = DateOfBirth;

            Mode = enMode.Update;
        }

        public clsBusinessClientLayer()
        {
            this.ClientID = -1;
            this.PeopleID = -1;
            this.FirstName = "";
            this.LastName = "";
            this.AccountNumber = "";
            this.ClientPassword = "";
            this.AccountBalance = 0;
            this.Phone = "";
            this.Email = "";
            this.Address = "";
            this.DateOfBirth = DateTime.Now;

            Mode = enMode.AddNew;
        }

        private bool _AddNewClient()
        {
            this.PeopleID=clsClientDataAccessLayer.AddNewPeople(this.FirstName,this.LastName,this.DateOfBirth,this.Phone,
                this.Email,this.Address);
            this.ClientID = clsClientDataAccessLayer.AddNewClient(this.PeopleID, this.AccountNumber, this.ClientPassword, this.AccountBalance);

            return (this.PeopleID != -1 && this.ClientID != -1);
        }

        private bool _UpdateClient()
        {
            return clsClientDataAccessLayer.UpdateClient(this.AccountNumber,this.PeopleID,this.ClientID,this.FirstName, this.LastName,this.DateOfBirth,
                this.Phone, this.Email, this.Address,this.ClientPassword,this.AccountBalance);
        }

        public static int GetActiveClients()
        {
            return clsClientDataAccessLayer.GetActiveClients();
        }

        public static float GetTotalBalances()
        {
            return clsClientDataAccessLayer.GetTotalBalaces();
        }

        public static DataTable GetAllClientsInfo()
        {
            return clsClientDataAccessLayer.GetAllClientsInfo();
        }

        public static DataTable SearchClientbyAcountNumber(string AcountNumber)
        {

            return clsClientDataAccessLayer.SearchClientByAcountNumber(AcountNumber);
        }

        public static clsBusinessClientLayer GetClientInfoByAccountNumber(string AccountNumber)
        {
            int ClientID = -1,PeopleID=-1; float AccountBalance = 0;
            string FirstName = "", LastName = "", Email = "", Phone = "", Address = "", ClientPassword = "";
            DateTime DateOfBirth =DateTime.Today;
            if(clsClientDataAccessLayer.GetClientInfoByAcountNumber(ref ClientID,ref PeopleID, AccountNumber, ref FirstName, ref LastName, ref Email, ref Phone,
              ref Address, ref AccountBalance,ref ClientPassword,ref DateOfBirth))
            {
                return new clsBusinessClientLayer(ClientID,PeopleID, FirstName, LastName, AccountNumber, 
                    ClientPassword, AccountBalance, Phone, Email, Address, DateOfBirth); ;
            }
            else
            {
                return null;
            }
        }

        public static bool FindeClientByAccountNumber(string AccountNumber )
        {
            return clsClientDataAccessLayer.FindClientByAccountNumber(AccountNumber);
        }

        public static bool PhoneIsExsit(string Phone)
        {
            return clsClientDataAccessLayer.PhoneIsExiste(Phone);
        }

        public bool Save()
        {
            switch (Mode) 
            {
                case enMode.AddNew:
                    if(_AddNewClient())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false ;
                    }
                case enMode.Update:
                    return _UpdateClient();
            }
            return false;
        }

        public static bool DeleteClient(int ClientID, int PeopleID)
        {
            return (clsClientDataAccessLayer.DeleteClient(ClientID) && clsClientDataAccessLayer.DeletePeople(PeopleID));
        }

        public static DataTable GetTransactionLog()
        {
            return clsClientDataAccessLayer.GetTransactionLog();

        }

        public static bool SetTransaction(string TransactionName, int LogUserID, string AccountNumber, float Amount, string AccountTransferTo)
        {
            return clsClientDataAccessLayer.SetTransaction(TransactionName, LogUserID, AccountNumber, Amount, AccountTransferTo);
        }





    }
}
