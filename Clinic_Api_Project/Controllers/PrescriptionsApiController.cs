using Clinic_Api_Project.Requests;
using Clinic_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Clinic_Api_Project.Controllers
{
    [Authorize(Roles = "Admin")]
    [Authorize]
    [Route("api/Prescriptions")]
    [ApiController]
    public class PrescriptionsApiController : ControllerBase
    {


        [HttpGet("All", Name = "GetAllPrescriptions")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<PrescriptionsDTO>> GetAllPrescriptions()
        {

            List<PrescriptionsDTO> clsPrescriptions = Clinic_BuisnessLayer.clsPrescriptions.GetAllPrescriptions();
            if (clsPrescriptions.Count == 0)
            {
                return NotFound("No Presciption Found!");
            }
            return Ok(clsPrescriptions);

        }


        [HttpPost(Name = "AddPresciption")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<PrescriptionsDTO> AddNewPresciption(clsPrescriptionsRequestDTo NewPrescriptionsDTO)
        {

            Clinic_BuisnessLayer.clsPrescriptions clsPrescriptions = new Clinic_BuisnessLayer.clsPrescriptions(new PrescriptionsDTO(
            0, NewPrescriptionsDTO.MedicalRecordID,
               NewPrescriptionsDTO.MedicationName, NewPrescriptionsDTO.Dosage, NewPrescriptionsDTO.Frequency, NewPrescriptionsDTO.StartDate
               , NewPrescriptionsDTO.EndDate, NewPrescriptionsDTO.SpecialInstructions));

            if (!clsPrescriptions.Save())
            {
                return BadRequest("Invalid Prescriptions DTO  data.");
            }
            PrescriptionsDTO prescriptionsDTO = new PrescriptionsDTO(clsPrescriptions.PrescriptionID, NewPrescriptionsDTO.MedicalRecordID,
               NewPrescriptionsDTO.MedicationName, NewPrescriptionsDTO.Dosage, NewPrescriptionsDTO.Frequency, NewPrescriptionsDTO.StartDate
               , NewPrescriptionsDTO.EndDate, NewPrescriptionsDTO.SpecialInstructions);
 
            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.
            return CreatedAtRoute("GetPrescriptionsById", new { id = prescriptionsDTO.PrescriptionID }, prescriptionsDTO);
        }


        [HttpGet("{id}", Name = "GetPrescriptionsById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<PrescriptionsDTO> GetPrescriptionsById(int id)
            {

                if (id < 1)
                {
                    return BadRequest($"Not accepted ID {id}");
                }

                Clinic_BuisnessLayer.clsPrescriptions clsPrescriptions = Clinic_BuisnessLayer.clsPrescriptions.Find(id);

                if (clsPrescriptions == null)
                {
                    return NotFound($"Prescriptions with ID {id} not found.");
                }

                //here we get only the DTO object to send it back.
                PrescriptionsDTO PDTO = clsPrescriptions.PDTO;

                return Ok(PDTO);
            }


        [HttpPut("{id}", Name = "UpdatePrescriptions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<PrescriptionsDTO> UpdatePrescriptions(int id, PrescriptionsDTO updatedPrescriptionsDTO)
        {
            if (updatedPrescriptionsDTO == null || id < 1|| updatedPrescriptionsDTO.MedicalRecordID<=0||
                string .IsNullOrEmpty(updatedPrescriptionsDTO.MedicationName))
            {
                return BadRequest("Invalid Prescriptions data.========");
            }

            Clinic_BuisnessLayer.clsPrescriptions Prescriptions = Clinic_BuisnessLayer.clsPrescriptions.Find(id);

            if (Prescriptions == null)
            {
                return NotFound($"Prescriptions with ID {id} not found.");
            }
            Prescriptions.PrescriptionID = updatedPrescriptionsDTO.PrescriptionID;
            Prescriptions.MedicalRecordID = updatedPrescriptionsDTO.MedicalRecordID;
            Prescriptions.MedicationName = updatedPrescriptionsDTO.MedicationName;
            Prescriptions.Dosage = updatedPrescriptionsDTO.Dosage;
            Prescriptions.Frequency = updatedPrescriptionsDTO.Frequency;
            Prescriptions.StartDate = updatedPrescriptionsDTO.StartDate;
            Prescriptions.EndDate = updatedPrescriptionsDTO.EndDate;
            Prescriptions.SpecialInstructions = updatedPrescriptionsDTO.SpecialInstructions;


            if (!Prescriptions.Save())
                return BadRequest("Invalid  Prescriptions data............");
            else

                return Ok(Prescriptions.PDTO);
        }


        [HttpDelete("{id}", Name = "DeletePrescriptions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeletePrescriptions(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            // var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);
            // StudentDataSimulation.StudentsList.Remove(student);

            if (Clinic_BuisnessLayer.clsPrescriptions.Delete(id))
                return Ok($"DeletePrescriptions with ID {id} has been deleted.");
            else
                return NotFound($"DeletePrescriptions with ID {id} not found. no rows deleted!");
        }


    }
}
