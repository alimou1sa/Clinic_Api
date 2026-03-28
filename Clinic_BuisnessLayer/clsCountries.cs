using Clinic_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_BuisnessLayer
{
    public class clsCountries
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int CountryID { set; get; }
        public string CountryName { set; get; }

        public CountriesDTO CDTO
        {
            get
            {
                return (new CountriesDTO(this.CountryID, this.CountryName));
            }
        }

        public clsCountries(CountriesDTO CDTO, enMode cMode = enMode.AddNew)
        {
            this.CountryID = CDTO.CountryID;
            this.CountryName = CDTO.CountryName;
            Mode = cMode;
        }
   
        public static List<CountriesDTO> GetListCountries()
        {

            return clsCountriesDataAccess.GetListCountries();
        }

        public static clsCountries FindByID(int CountryID)
        {


            CountriesDTO CDTO = clsCountriesDataAccess.GetCountriesInfoByID(CountryID);

            if (CDTO != null)
            {
                return new clsCountries(CDTO, enMode.Update);

            }

            return null;

        }

        private bool _AddNewCountries()
        {
            if (CDTO == null || string.IsNullOrEmpty(CDTO.CountryName))
            {
                return false;
            }
            this.CountryID =  clsCountriesDataAccess.AddNewCountries(CDTO);

            return (this.CountryID != -1);
        }

        private bool _UpdateCountries()
        {
            return  clsCountriesDataAccess.UpdateCountries(CDTO);
        }
     
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCountries())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateCountries();

            }
            return false;
        }

        public static  bool DeleteCountries(int CountryID)
        {
            return  clsCountriesDataAccess.DeleteCountries(CountryID);
        }

        public static clsCountries FindByCountryName(string  CountryName)
        {


            CountriesDTO CDTO = clsCountriesDataAccess.GetCountryInfoByName(CountryName);

            if (CDTO != null)
            {
                return new clsCountries(CDTO, enMode.Update);

            }

            return null;

        }

    }
}
