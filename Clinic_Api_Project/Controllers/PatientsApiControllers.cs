using Clinic_Api_Project.Requests;
using Clinic_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_Api_Project.Controllers
{
    [Authorize(Roles = "Admin")]
    [Authorize]
    [Route("api/Patients")]
    [ApiController]
    public class PatientsApiControllers : ControllerBase
    {

        [Authorize(Roles = "Admin")]
        [HttpGet("All", Name = "GetAllPatients")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<PatientViewAllDto>> GetAllPatients()
        {

            List<PatientViewAllDto> PatientViewAll= Clinic_BuisnessLayer.clsPatients.GetAllPatients();
            if (PatientViewAll.Count == 0)
            {
                return NotFound("No User Found!");
            }
            return Ok(PatientViewAll);
        }
        [HttpPost(Name = "AddPatient")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<FullPatientDto> AddNewPatient(clsPatientsRequestDTO FPDto)
        {

            Clinic_BuisnessLayer.clsPatients Patient = new Clinic_BuisnessLayer.clsPatients(new FullPatientDto(0, 0,
               FPDto.NationalNo, FPDto.FirstName, FPDto.SecondName, FPDto.ThirdName,
               FPDto.LastName, FPDto.DateOfBirth, FPDto.Gendor, FPDto.Address, FPDto.Phone,
               FPDto.Email, FPDto.NationalityCountryID, FPDto.ImagePath));

            if (!Patient.Save())
            {
                return BadRequest("Invalid Patient data.");
            }
            FullPatientDto fullPatientDto = new FullPatientDto(Patient.PatientID, Patient.PersonID, FPDto.NationalNo, FPDto.FirstName, FPDto.SecondName, FPDto.ThirdName,
                FPDto.LastName, FPDto.DateOfBirth, FPDto.Gendor, FPDto.Address, FPDto.Phone,
                FPDto.Email, FPDto.NationalityCountryID, FPDto.ImagePath);

            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.
            return CreatedAtRoute("GetPatientById", new { id = fullPatientDto.PatientID }, fullPatientDto);

        }
        [HttpGet("FinfByID/{id}", Name = "GetPatientById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<FullPatientDto> GetPatientById(int id)
        {

            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            Clinic_BuisnessLayer.clsPatients clsPatients = Clinic_BuisnessLayer.clsPatients.Find(id);

            if (clsPatients == null)
            {
                return NotFound($"User with ID {id} not found.");
            }
            //here we get only the DTO object to send it back.

            FullPatientDto FPDTO = clsPatients.FPDTO;

            return Ok(FPDTO);
        }

        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdatePatient")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<FullPatientDto> UpdatePatient(int id, FullPatientDto FDto)
        {
            if (FDto == null || id <= 0 || string.IsNullOrEmpty(FDto.NationalNo) || string.IsNullOrEmpty(FDto.FirstName)
                || string.IsNullOrEmpty(FDto.LastName) || string.IsNullOrEmpty(FDto.Email)
                || FDto.NationalityCountryID <= 0 )
            {
                return BadRequest("Invalid Patient data.");
            }


            Clinic_BuisnessLayer.clsPatients clsPatients = Clinic_BuisnessLayer.clsPatients.Find(id);


            if (clsPatients == null)
            {
                return NotFound($"Patients with ID {id} not found.");
            }

            clsPatients.PatientID = FDto.PatientID;
            clsPatients.PersonID = FDto.PersonID;

            clsPatients.NationalNo = FDto.NationalNo;
            clsPatients.FirstName = FDto.FirstName;
            clsPatients.ThirdName = FDto.ThirdName;
            clsPatients.SecondName = FDto.SecondName;
            clsPatients.LastName = FDto.LastName;
            clsPatients.Address = FDto.Address;
            clsPatients.Phone = FDto.Phone;
            clsPatients._ImagePath = FDto.ImagePath;
            clsPatients.NationalityCountryID = FDto.NationalityCountryID;
            clsPatients.PersonID = FDto.PersonID;
            clsPatients.DateOfBirth = FDto.DateOfBirth;
            clsPatients.Gendor = FDto.Gendor;


            if (!clsPatients.Save())
                return BadRequest("Invalid Patient data........");
            else
                return Ok(clsPatients.FPDTO);
        }

        [HttpDelete("{id}", Name = "DeletePatient")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeletePatient(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            Clinic_BuisnessLayer.clsPatients clsPatients = Clinic_BuisnessLayer.clsPatients.Find(id);


            if (clsPatients == null)
            {
                return NotFound($"Patients with ID {id} not found.");
            }

            if (clsPatients.DeletePatient())

                return Ok($"Patient with ID {id} has been deleted.");
            else
                return NotFound($"Patient with ID {id} not found. no rows deleted!");
        }

    }
}
