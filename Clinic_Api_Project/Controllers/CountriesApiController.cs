using Clinic_DataAccessLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_Api_Project.Controllers
{
    [Route("api/Countries")]
    [ApiController]
    public class CountriesApiController : ControllerBase
    {

        [HttpGet("All", Name = "GetAllCountries")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<IEnumerable<CountriesDTO>> GetAllCountries()
        {

            List<CountriesDTO> CountriesList = Clinic_BuisnessLayer.clsCountries.GetListCountries();
            if (CountriesList.Count == 0)
            {
                return NotFound("No Countries  Found!");
            }
            return Ok(CountriesList);
        }


        [HttpPost(Name = "AddCountries")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<CountriesDTO> AddNewCountries(CountriesDTO CountriesDT)
        {
            //we validate the data here
            if (CountriesDT == null || string.IsNullOrEmpty(CountriesDT.CountryName))
            {
                return BadRequest("Invalid Country data.");
            }

            Clinic_BuisnessLayer.clsCountries Countriess = new Clinic_BuisnessLayer.clsCountries(new CountriesDTO(CountriesDT.CountryID
                , CountriesDT.CountryName));
            if (!Countriess.Save())
            {
                return BadRequest("Invalid Country data........");
            }

            CountriesDT.CountryID = Countriess.CountryID;

            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.
            return CreatedAtRoute("GetCountryByID",  new { ID = CountriesDT.CountryID }, CountriesDT);

        }

        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdateCountry")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<CountriesDTO> UpdateCountries(int id, CountriesDTO CountriesDTO)
        {
            if (CountriesDTO == null || string.IsNullOrEmpty(CountriesDTO.CountryName))
            {
                return BadRequest("Invalid Countries data.========");
            }


            Clinic_BuisnessLayer.clsCountries Countries = Clinic_BuisnessLayer.clsCountries.FindByID(id);


            if (Countries == null)
            {
                return NotFound($"Countries Statu with ID {id} not found.");
            }

            Countries.CountryName = CountriesDTO.CountryName;
            Countries.CountryID = CountriesDTO.CountryID;



            if (!Countries.Save())
                return BadRequest("Invalid Countries data.........................");
            else

                return Ok(Countries.CDTO);

        }



      /*  [HttpGet("ByCountryName/{CountryName}", Name = "GetCountryByCountryName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<CountriesDTO> GetCountriesByCountryName(string CountryName)
        {

            if (string .IsNullOrEmpty(CountryName))
            {
                return BadRequest($"Not accepted ID {CountryName}");
            }

            Clinic_BuisnessLayer.clsCountries Countries = Clinic_BuisnessLayer.clsCountries.FindByCountryName(CountryName);

            if (Countries == null)
            {
                return NotFound($"Countries  with Country Name {CountryName} not found.");
            }

            //here we get only the DTO object to send it back.
            CountriesDTO CDTO = Countries.CDTO;


            return Ok(CDTO);

        }
     */


        //here we use HttpDelete method
        [HttpDelete("{id}", Name = "DeleteCountry")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteCountry(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }


            if (Clinic_BuisnessLayer.clsCountries.DeleteCountries(id))
                return Ok($"Country  with ID {id} has been deleted.");
            else
                return NotFound($"Country with ID {id} not found. no rows deleted!");
        }



        [HttpGet("{id}", Name = "GetCountryByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<CountriesDTO> GetCountryByID(int id)
        {

            if (id <= 0)
            {
                return BadRequest($"Not accepted ID] {id}");
            }

            Clinic_BuisnessLayer.clsCountries Countries = Clinic_BuisnessLayer.clsCountries.FindByID(id);

            if (Countries == null)
            {
                return NotFound($"Countries  with Country ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            CountriesDTO CDTO = Countries.CDTO;


            return Ok(CDTO);

        }

    }
}
