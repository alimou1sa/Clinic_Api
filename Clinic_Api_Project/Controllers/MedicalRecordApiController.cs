using Clinic_Api_Project.Requests;
using Clinic_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_Api_Project.Controllers
{
    [Authorize(Roles = "Admin")]
    [Authorize]
    [Route("api/MedicalRecord")]
    [ApiController]
    public class MedicalRecordApiController : ControllerBase
    {

        [HttpGet("All", Name = "GetAllMedicalRecord")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<MedicalRecordDTO>> GetAllMedicalRecord()
        {

            List<MedicalRecordDTO> clsMedicalRecord = Clinic_BuisnessLayer.clsMedicalRecord.GetAllMedicalRecord();
            if (clsMedicalRecord.Count == 0)
            {
                return NotFound("No Medical Record Found!");
            }
            return Ok(clsMedicalRecord);

        }

        [HttpPost(Name = "AddMedicalRecord")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<MedicalRecordDTO> AddNewMedicalRecord(clsMedicalRecordRequestDTO NewMedicalRecordDTO)
        {


            Clinic_BuisnessLayer.clsMedicalRecord clsMedicalRecord = new Clinic_BuisnessLayer.clsMedicalRecord(new MedicalRecordDTO(0,
               NewMedicalRecordDTO.visitDescription, NewMedicalRecordDTO.Diagnosis, NewMedicalRecordDTO.Notes));
            if (!clsMedicalRecord.Save())
            {
                return BadRequest("Invalid  Medical Record  data.");
            }

            MedicalRecordDTO medicalRecordDTO = new MedicalRecordDTO(clsMedicalRecord.MedicalRecordID,
                NewMedicalRecordDTO.visitDescription, NewMedicalRecordDTO.Diagnosis, NewMedicalRecordDTO.Notes);


            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.
            return CreatedAtRoute("GetMedicalRecordById", new { id = medicalRecordDTO.MedicalRecordID }, medicalRecordDTO);

        }
     
        
        
        
        [HttpGet("{id}", Name = "GetMedicalRecordById")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<MedicalRecordDTO> GetMedicalRecordById(int id)
        {

            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            Clinic_BuisnessLayer.clsMedicalRecord clsMedicalRecord = Clinic_BuisnessLayer.clsMedicalRecord.Find(id);

            if (clsMedicalRecord == null)
            {
                return NotFound($"MedicalRecord with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            MedicalRecordDTO MRDTO = clsMedicalRecord.MRDTO;


            return Ok(MRDTO);
        }

        [HttpPut("{id}", Name = "UpdateMedicalRecord")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<MedicalRecordDTO> UpdateMedicalRecord(int id, MedicalRecordDTO updatedMedicalRecordDTO)
        {
            if (updatedMedicalRecordDTO == null || id < 1 )
            {
                return BadRequest("Invalid Medical Record data.========");
            }



            Clinic_BuisnessLayer.clsMedicalRecord clsMedicalRecord = Clinic_BuisnessLayer.clsMedicalRecord.Find(id);



            if (clsMedicalRecord == null)
            {
                return NotFound($"Medical Record with ID {id} not found.");
            }

            clsMedicalRecord.MedicalRecordID = updatedMedicalRecordDTO.MedicalRecordID;
            clsMedicalRecord.visitDescription = updatedMedicalRecordDTO.visitDescription;
            clsMedicalRecord.Diagnosis = updatedMedicalRecordDTO.Diagnosis;
            clsMedicalRecord.Notes = updatedMedicalRecordDTO.Notes;
 


            if (!clsMedicalRecord.Save())
                return BadRequest("Invalid  Medical Record data.........................");
            else

                return Ok(clsMedicalRecord.MRDTO);

        }
   
        
        [HttpDelete("{id}", Name = "DeleteMedicalRecord")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteMedicalRecord(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            // var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);
            // StudentDataSimulation.StudentsList.Remove(student);

            if (Clinic_BuisnessLayer.clsMedicalRecord.Delete(id))
                return Ok($"Medical Record with ID {id} has been deleted.");
            else
                return NotFound($"Medical Record with ID {id} not found. no rows deleted!");
        }





    }
}
