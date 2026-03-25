using Clinic_BuisnessLayer;
using Clinic_DataAccessLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_Api_Project.Controllers
{
    [Route("api/AppointmentsStats")]
    [ApiController]
    public class AppointmentStatsApiController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllAppointmentsStatus")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]


        public ActionResult<IEnumerable<AppointmentStatusDTO>> GetAllAppointmentStatus()
        {

            List<AppointmentStatusDTO> AppointmentStatusList = Clinic_BuisnessLayer.clsAppointmentStatus.GetAllAppointmentStatus();
            if (AppointmentStatusList.Count == 0)
            {
                return NotFound("No Appointment Status  Found!");
            }
            return Ok(AppointmentStatusList); 
        }

        //for add new we use Http Post

        [HttpPost(Name = "AddAppointmentStatus")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<AppointmentStatusDTO> AddNewAppointmentStatus(AppointmentStatusDTO AppointmtStatusDTO)
        {
            //we validate the data here
            if (AppointmtStatusDTO == null || string.IsNullOrEmpty( AppointmtStatusDTO.StatusName)  )
            {
                return BadRequest("Invalid Appointment Status data.=========");
            }

            Clinic_BuisnessLayer.clsAppointmentStatus appointmentStatus = new Clinic_BuisnessLayer.clsAppointmentStatus(new AppointmentStatusDTO(AppointmtStatusDTO.StatusID
                , AppointmtStatusDTO.StatusName));
            if (!appointmentStatus.Save())
            {
                return BadRequest("Invalid Appointment Status data........");
            }

            AppointmtStatusDTO.StatusID = appointmentStatus.StatusID;

            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.
            return CreatedAtRoute("GetAppointmentStatsById", new { id = AppointmtStatusDTO.StatusID }, AppointmtStatusDTO);

        }

        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdateAppointmentStatus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<AppointmentStatusDTO> UpdateAppointmentStats(int id, AppointmentStatusDTO AppointmtStatusDTO)
        {
            if (AppointmtStatusDTO == null || string.IsNullOrEmpty(AppointmtStatusDTO.StatusName))
            {
                return BadRequest("Invalid Appointment data.========");
            }


            Clinic_BuisnessLayer.clsAppointmentStatus AppointmentStatus = Clinic_BuisnessLayer.clsAppointmentStatus.Find(id);


            if (AppointmentStatus == null)
            {
                return NotFound($"Appointment Statu with ID {id} not found.");
            }

            AppointmentStatus.StatusName = AppointmtStatusDTO.StatusName;
            AppointmentStatus.StatusID = AppointmtStatusDTO.StatusID;



            if (!AppointmentStatus.Save())
                return BadRequest("Invalid Appointment Stats data.........................");
            else

                return Ok(AppointmentStatus.ASDTO);

            }


        [HttpGet("{id}", Name = "GetAppointmentStatsById")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<AppointmentStatusDTO> GetAppointmentStatsById(int id)
        {

            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            Clinic_BuisnessLayer.clsAppointmentStatus appointmentStat = Clinic_BuisnessLayer.clsAppointmentStatus.Find(id);

            if (appointmentStat == null)
            {
                return NotFound($"Appointment Stats with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            AppointmentStatusDTO ASDTO = appointmentStat.ASDTO;


            return Ok(ASDTO);

        }

        //here we use HttpDelete method
        [HttpDelete("{id}", Name = "DeleteAppointmentStats")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteAppointmentStats(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }


            if (Clinic_BuisnessLayer.clsAppointmentStatus.Delete(id))
                return Ok($"Appointment Statu with ID {id} has been deleted.");
            else
                return NotFound($"Appointment Statu with ID {id} not found. no rows deleted!");
        }

    }
}
