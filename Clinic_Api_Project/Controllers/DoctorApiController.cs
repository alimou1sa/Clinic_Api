using Clinic_Api_Project.Requests;
using Clinic_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Clinic_DataAccessLayer.clsDoctorData;

namespace Clinic_Api_Project.Controllers
{

    [Authorize(Roles = "Admin")]
    [Authorize]
    [Route("api/Doctor")]
    [ApiController]
    public class DoctorApiController : ControllerBase
    {


        [HttpGet("All", Name = "GetAllDoctors")] 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<DoctorViewAllDto>> GetAllDoctors()
        {

            List<DoctorViewAllDto> DoctorViewAll = Clinic_BuisnessLayer.clsDoctor.GetAllDoctor();
            if (DoctorViewAll.Count == 0)
            {
                return NotFound("No Doctor Found!");
            }
            return Ok(DoctorViewAll);
        }



        [HttpPost(Name = "AddDoctor")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<FullDoctorDTO> AddNewDoctor(clsDoctorReuestDto DRDTO)
        {


            Clinic_BuisnessLayer.clsDoctor doctor = new Clinic_BuisnessLayer.clsDoctor(new FullDoctorDTO(0, DRDTO.Specialization,0,
               DRDTO.NationalNo, DRDTO.FirstName, DRDTO.SecondName, DRDTO.ThirdName, DRDTO.LastName, DRDTO.DateOfBirth, DRDTO.Gendor,
               DRDTO.Address, DRDTO.Phone, DRDTO.Email, DRDTO.NationalityCountryID, DRDTO.ImagePath));
           
     
            if (!doctor.Save())
            {
                return BadRequest("Invalid Doctor data.");
            }


            FullDoctorDTO fullDoctorDTO = new FullDoctorDTO(doctor.DoctorID, DRDTO.Specialization, doctor.PersonID,
               DRDTO.NationalNo, DRDTO.FirstName, DRDTO.SecondName, DRDTO.ThirdName, DRDTO.LastName, DRDTO.DateOfBirth, DRDTO.Gendor,
               DRDTO.Address, DRDTO.Phone, DRDTO.Email, DRDTO.NationalityCountryID, DRDTO.ImagePath);


            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.

            return CreatedAtRoute("GetDoctorById", new { id = fullDoctorDTO.DoctorID }, fullDoctorDTO);

        }



        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdateDoctor")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<FullDoctorDTO> UpdateDoctor(int id, FullDoctorDTO fullDoctorDTO)
        {
            if (fullDoctorDTO == null || id <= 0 || string.IsNullOrEmpty(fullDoctorDTO.NationalNo) || string.IsNullOrEmpty(fullDoctorDTO.FirstName)
                || string.IsNullOrEmpty(fullDoctorDTO.LastName) || string.IsNullOrEmpty(fullDoctorDTO.Email)
                || fullDoctorDTO.NationalityCountryID <= 0 || string.IsNullOrEmpty(fullDoctorDTO.Specialization))
            {
                return BadRequest("Invalid Doctor data.");
            }


            Clinic_BuisnessLayer.clsDoctor clsDoctor = Clinic_BuisnessLayer.clsDoctor.Find(id);


            if (clsDoctor == null)
            {
                return NotFound($"Doctor with ID {id} not found.");
            }

            clsDoctor.DoctorID = fullDoctorDTO.DoctorID;
            clsDoctor.Specialization = fullDoctorDTO.Specialization;
            clsDoctor.PersonID = fullDoctorDTO.PersonID;
       
            clsDoctor.NationalNo = fullDoctorDTO.NationalNo;
            clsDoctor.FirstName = fullDoctorDTO.FirstName;
            clsDoctor.ThirdName = fullDoctorDTO.ThirdName;
            clsDoctor.SecondName = fullDoctorDTO.SecondName;
            clsDoctor.LastName = fullDoctorDTO.LastName;
            clsDoctor.Address = fullDoctorDTO.Address;
            clsDoctor.Phone = fullDoctorDTO.Phone;
            clsDoctor._ImagePath = fullDoctorDTO.ImagePath;
            clsDoctor.NationalityCountryID = fullDoctorDTO.NationalityCountryID;
            clsDoctor.PersonID = fullDoctorDTO.PersonID;
            clsDoctor.DateOfBirth = fullDoctorDTO.DateOfBirth;
            clsDoctor.Gendor = fullDoctorDTO.Gendor;


            if (!clsDoctor.Save())
                return BadRequest("Invalid Doctor data........");
            else
                return Ok(clsDoctor.FDDTO);

        }


        [HttpGet("FinfByID/{id}", Name = "GetDoctorById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<FullDoctorDTO> GetDoctorById(int id)
        {

            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            Clinic_BuisnessLayer.clsDoctor clsDoctor = Clinic_BuisnessLayer.clsDoctor.Find(id);

            if (clsDoctor == null)
            {
                return NotFound($"Doctor with ID {id} not found.");
            }
            //here we get only the DTO object to send it back.

            FullDoctorDTO FDDTO = clsDoctor.FDDTO;

            return Ok(FDDTO);
        }


        [HttpDelete("{id}", Name = "DeleteDoctor")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteDoctor(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            Clinic_BuisnessLayer.clsDoctor clsUsers = Clinic_BuisnessLayer.clsDoctor.Find(id);


            if (clsUsers == null)
            {
                return NotFound($"Doctor with ID {id} not found.");
            }

            if (clsUsers.DeleteDoctor())

                return Ok($"Doctor with ID {id} has been deleted.");
            else
                return NotFound($"Doctor with ID {id} not found. no rows deleted!");
        }


    }
}
