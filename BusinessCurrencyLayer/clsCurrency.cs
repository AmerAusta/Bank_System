using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataCurrencyLayer;
namespace BusinessCurrencyLayer
{
    public class clsCurrency
    {
        public int CurrencyID {  get; set; }
        public string Country {  get; set; }
        public string CurrencyName { get; set; }
        public decimal CurrencyAgainstTheDollar { get; set; }

        public clsCurrency()
        {
            CurrencyID = 0;
            Country = "";
            CurrencyName = "";
            CurrencyAgainstTheDollar = 0;

        }

        private clsCurrency(int CurrencyID, string Country, string CurrencyName,decimal CurrencyAgainstTheDollar)
        {
            this.CurrencyID = CurrencyID;
            this.Country = Country;
            this.CurrencyName = CurrencyName;
            this.CurrencyAgainstTheDollar = CurrencyAgainstTheDollar;
        }

        public static DataTable GetAllCountry()
        {
            return clsDataCurrencyLayer.GetAllCurrencyCountry();
        }
         
        public static clsCurrency GetCurrencyByCountryName(string Country)
        {
            int CurrencyID = 0;
            string CurrencyName = "";
            decimal CurrencyAgainstTheDollar = 0;
            if (clsDataCurrencyLayer.GetCurrencyByCountryName(ref CurrencyID, Country, ref CurrencyName, ref CurrencyAgainstTheDollar))
            {
                return new clsCurrency(CurrencyID, Country, CurrencyName, CurrencyAgainstTheDollar);
            }
            else
            {
                return null;
            }
        }
        
    }
}
