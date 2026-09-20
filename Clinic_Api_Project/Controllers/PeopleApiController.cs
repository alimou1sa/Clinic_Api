using Clinic_Api_Project.Requests;
using Clinic_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_Api_Project.Controllers
{
    [Authorize(Roles = "Admin")]
    [Authorize]
    [Route("api/People")]
    [ApiController]
    public class PeopleApiController : ControllerBase
    {

        [HttpPost(Name = "AddPerson")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<PeopleDTO> AddNewPerson(clsPersonRequestDto NewPeopleDTO)
        {
         
            Clinic_BuisnessLayer.clsPeople Person = new Clinic_BuisnessLayer.clsPeople(new PeopleDTO(-1,
               NewPeopleDTO.NationalNo, NewPeopleDTO.FirstName, NewPeopleDTO.SecondName, NewPeopleDTO.ThirdName,
               NewPeopleDTO.LastName, NewPeopleDTO.DateOfBirth, NewPeopleDTO.Gendor, NewPeopleDTO.Address,NewPeopleDTO.Phone, 
               NewPeopleDTO.Email, NewPeopleDTO.NationalityCountryID, NewPeopleDTO.ImagePath));

            if (!Person.Save())
            {
                return BadRequest("Invalid Person data.");
            }


            PeopleDTO peopleDTOResponse = new PeopleDTO(Person.PersonID, NewPeopleDTO.NationalNo, NewPeopleDTO.FirstName, NewPeopleDTO.SecondName, NewPeopleDTO.ThirdName,
               NewPeopleDTO.LastName, NewPeopleDTO.DateOfBirth, NewPeopleDTO.Gendor, NewPeopleDTO.Address, NewPeopleDTO.Phone,
               NewPeopleDTO.Email, NewPeopleDTO.NationalityCountryID, NewPeopleDTO.ImagePath);
                

            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.
            return CreatedAtRoute("GetPersonById", new { id = peopleDTOResponse.PersonID }, peopleDTOResponse);
        }



        //here we use HttpDelete method
        [HttpDelete("{id}", Name = "DeletePerson")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeletePerson(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            // var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);
            // StudentDataSimulation.StudentsList.Remove(student);

            if (Clinic_BuisnessLayer.clsPeople.DeletePerson(id))

                return Ok($"Person with ID {id} has been deleted.");
            else
                return NotFound($"Person with ID {id} not found. no rows deleted!");
        }




        [HttpGet("FinfByID/{id}", Name = "GetPersonById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<PeopleDTO> GetPersonById(int id)
        {

            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            Clinic_BuisnessLayer.clsPeople clsPeople = Clinic_BuisnessLayer.clsPeople.FindByID(id);

            if (clsPeople == null)
            {
                return NotFound($"Person with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            PeopleDTO PDTO = clsPeople.PDTO;


            return Ok(PDTO);

        }


        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdatePerson")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<PeopleDTO> UpdatePerson(int id, PeopleDTO UpdatePeople)
        {
            if (UpdatePeople == null ||
                UpdatePeople.PersonID <= 0 || string.IsNullOrEmpty(UpdatePeople.NationalNo) || string.IsNullOrEmpty(UpdatePeople.FirstName)
                || string.IsNullOrEmpty(UpdatePeople.LastName) || string.IsNullOrEmpty(UpdatePeople.Email)
                || UpdatePeople.NationalityCountryID <= 0)
            {
                return BadRequest("Invalid Person data.========");
            }


            Clinic_BuisnessLayer.clsPeople clsPeople = Clinic_BuisnessLayer.clsPeople.FindByID(id);


            if (clsPeople == null)
            {
                return NotFound($"Person with ID {id} not found.");
            }
            clsPeople.NationalNo = UpdatePeople.NationalNo;
            clsPeople.FirstName = UpdatePeople.FirstName;
            clsPeople.ThirdName = UpdatePeople.ThirdName;
            clsPeople.SecondName = UpdatePeople.SecondName;
            clsPeople.LastName = UpdatePeople.LastName;
            clsPeople.Address = UpdatePeople.Address;
            clsPeople.Phone = UpdatePeople.Phone;
            clsPeople._ImagePath = UpdatePeople.ImagePath;
            clsPeople.NationalityCountryID = UpdatePeople.NationalityCountryID;
            clsPeople.PersonID = UpdatePeople.PersonID;
            clsPeople.DateOfBirth = UpdatePeople.DateOfBirth;
            clsPeople.Gendor = UpdatePeople.Gendor;


            if (!clsPeople.Save())
                return BadRequest("Invalid Person data.........................");
            else

                return Ok(clsPeople.PDTO);

        }




        [HttpGet("BY/{NationalNo}", Name = "GetPersonByNationalNo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
           public ActionResult<PeopleDTO> GetPersonByNationalNo(string  NationalNo)
        {

            if (string .IsNullOrEmpty(NationalNo))
            {
                return BadRequest($"Not accepted ID {NationalNo}");
            }

            Clinic_BuisnessLayer.clsPeople clsPeople = Clinic_BuisnessLayer.clsPeople.FindByNationalNo(NationalNo);

            if (clsPeople == null)
            {
                return NotFound($"Person with ID {NationalNo} not found.");
            }
            //here we get only the DTO object to send it back.
            PeopleDTO PDTO = clsPeople.PDTO;

            return Ok(PDTO);

        }



        [HttpGet("/{ID}", Name = "IsPersonExistByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<PeopleDTO> IsPersonExistByID(int ID)
        {

            if (ID < 1 )
            {
                return BadRequest($"Not accepted ID {ID}");
            }

            bool IsActive = Clinic_BuisnessLayer.clsPeople.IsPersonExistByID(ID);

            return Ok(IsActive);
        }




        [HttpGet("IsExistByNationalNo/{NationalNo}", Name = "IsPersonExistByNationalNo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<PeopleDTO> IsPersonExisByNAtionalNot(string  NationalNo)
        {

            if (string .IsNullOrEmpty(NationalNo))
            {
                return BadRequest($"Not accepted ID {NationalNo}");
            }

            bool IsActive = Clinic_BuisnessLayer.clsPeople.IsPersonExisByNAtionalNot(NationalNo);

            return Ok(IsActive);
        }


    }
}
