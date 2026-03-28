namespace Clinic_Api_Project.Requests
{
    public class clsCountriesRequestDTO
    {
        public clsCountriesRequestDTO( string CountryName)
        {
            this.CountryName = CountryName;
        }
        public string CountryName { get; set; }
    }
}
