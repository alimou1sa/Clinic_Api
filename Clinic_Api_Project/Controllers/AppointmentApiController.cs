using Clinic_DataAccessLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_Api_Project.Controllers
{
    [Route("api/Appointments")]
    [ApiController]
    public class AppointmentsApiController : ControllerBase
    {

        //for add new we use Http Post

        [HttpPost(Name = "AddAppointment")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<AppointmentDTO> AddNewAppointment(AppointmentDTO newAppointmentDTO)
        {
            //we validate the data here
            if (newAppointmentDTO == null ||
                newAppointmentDTO.PatientID <= 0 || newAppointmentDTO.DoctorID <= 0 || newAppointmentDTO.AppointmentID <= 0 )
            {
                return BadRequest("Invalid Appointment data.");
            }

            Clinic_BuisnessLayer.clsAppointment appointment = new Clinic_BuisnessLayer.clsAppointment(new AppointmentDTO(newAppointmentDTO.AppointmentID,
               newAppointmentDTO.PatientID, newAppointmentDTO.StatusID, newAppointmentDTO.MedicalRecordID, newAppointmentDTO.PaymentID,
               newAppointmentDTO.DoctorID, newAppointmentDTO.AppointmentDateAndTime));
            if(!appointment.Save())
            {
                return BadRequest("Invalid Appointment data.");
            }

            newAppointmentDTO.AppointmentID = appointment.AppointmentID;

            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.
            return CreatedAtRoute("GetAppointmenttById", new { id = newAppointmentDTO.AppointmentID }, newAppointmentDTO);

        }


        [HttpGet("All", Name = "GetAllAppointments")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<AppointmentDTO>> GetAllAppointment() 
        {

            List<AppointmentDTO> AppointmenList = Clinic_BuisnessLayer.clsAppointment.GetAllAppointment();
            if (AppointmenList.Count == 0)
            {
                return NotFound("No Appointmen Found!");
            }
            return Ok(AppointmenList);

        }


        //here we use HttpDelete method
        [HttpDelete("{id}", Name = "DeleteAppointment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteAppointment(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            // var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);
            // StudentDataSimulation.StudentsList.Remove(student);

            if (Clinic_BuisnessLayer.clsAppointment.Delete(id))

                return Ok($"Appointment with ID {id} has been deleted.");
            else
                return NotFound($"Appointment with ID {id} not found. no rows deleted!");
        }
        
        
        [HttpGet("{id}", Name = "GetAppointmentById")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<AppointmentDTO> GetAppointmentById(int id)
        {

            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            Clinic_BuisnessLayer.clsAppointment appointment = Clinic_BuisnessLayer.clsAppointment.Find(id);

            if (appointment == null)
            {
                return NotFound($"Appointment with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            AppointmentDTO ADTO = appointment.ADTO;


            return Ok(ADTO);

        }


        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdateAppointment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<AppointmentDTO> UpdateAppointment(int id, AppointmentDTO updatedAppointment)
        {
            if (updatedAppointment == null || id < 1 ||
                updatedAppointment.PatientID <= 0 || updatedAppointment.DoctorID <= 0 || updatedAppointment.AppointmentID <= 0)
            {
                return BadRequest("Invalid Appointment data.========");
            }


            Clinic_BuisnessLayer.clsAppointment Appointment = Clinic_BuisnessLayer.clsAppointment.Find(id);


            if (Appointment == null)
            {
                return NotFound($"Appointment with ID {id} not found.");
            }

            Appointment.DoctorID = updatedAppointment.DoctorID;
            Appointment.PatientID = updatedAppointment.PatientID;
            Appointment.PaymentID = updatedAppointment.PaymentID;
            Appointment.MedicalRecordID = updatedAppointment.MedicalRecordID;
            Appointment.AppointmentDateAndTime = updatedAppointment.AppointmentDateAndTime;
            Appointment.StatusID = updatedAppointment.StatusID;


            if(!Appointment.Save())
                return BadRequest("Invalid Appointment data.........................");
            else

            return Ok(Appointment.ADTO);

        }


        [HttpGet("{PatientID},{DoctorID}", Name = "IsActiveAppointmentExiste")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public ActionResult<AppointmentDTO> IsActiveAppointmentExiste(int PatientID, int DoctorID)
        {

            if (PatientID < 1|| DoctorID<1)
            {
                return BadRequest($"Not accepted PatientID {PatientID} OR DoctorID {DoctorID}");
            }


            bool IsActive = Clinic_BuisnessLayer.clsAppointment.IsActiveAppointmentExisteByPatientIDAndDoctorID(PatientID, DoctorID);
 

            return Ok(IsActive);

        }


    }
}
