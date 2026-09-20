using Clinic_Api_Project.Requests;
using Clinic_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize] 
[Route("api/Appointments")]
[ApiController]
public class AppointmentsApiController : ControllerBase
{
    private readonly IAuthorizationService _authorizationService;

    public AppointmentsApiController(IAuthorizationService authorizationService)
    {
        _authorizationService = authorizationService;
    }

    private async Task<bool> CanAccessAppointment(int doctorId, int patientId)
    {
        var doctorAuth = await _authorizationService.AuthorizeAsync(User, doctorId, "DoctorOwnerOrAdmin");
        if (doctorAuth.Succeeded) return true;

        var patientAuth = await _authorizationService.AuthorizeAsync(User, patientId, "PatientOwnerOrAdmin");
        return patientAuth.Succeeded;
    }


    [HttpPost(Name = "AddAppointment")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AppointmentDTO>> AddNewAppointment(clsAppointmentRequestDTO newAppointmentDTO)
    {
        if (!await CanAccessAppointment(newAppointmentDTO.DoctorID, newAppointmentDTO.PatientID))
            return Forbid();

        var appointment = new Clinic_BuisnessLayer.clsAppointment(new AppointmentDTO(
            0, newAppointmentDTO.PatientID, newAppointmentDTO.StatusID, newAppointmentDTO.MedicalRecordID,
            newAppointmentDTO.PaymentID, newAppointmentDTO.DoctorID, newAppointmentDTO.AppointmentDateAndTime));

        if (!appointment.Save())
            return BadRequest("Invalid Appointment data.");

        var appointmentDTO = new AppointmentDTO(appointment.AppointmentID, newAppointmentDTO.PatientID,
            newAppointmentDTO.StatusID, newAppointmentDTO.MedicalRecordID, newAppointmentDTO.PaymentID,
            newAppointmentDTO.DoctorID, newAppointmentDTO.AppointmentDateAndTime);

        return CreatedAtRoute("GetAppointmentById", new { id = appointmentDTO.AppointmentID }, appointmentDTO);
    }


    [Authorize(Roles = "Admin")]
    [HttpGet(Name = "GetAllAppointments")]
    public ActionResult<IEnumerable<AppointmentDTO>> GetAllAppointment()
    {
        var list = Clinic_BuisnessLayer.clsAppointment.GetAllAppointment();
        if (list.Count == 0) return NotFound("No Appointmen Found!");
        return Ok(list);
    }


    [HttpDelete("{id}", Name = "DeleteAppointment")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteAppointment(int id)
    {
        if (id < 1) return BadRequest($"Not accepted ID {id}");

        var appointment = Clinic_BuisnessLayer.clsAppointment.Find(id);
        if (appointment == null) return NotFound($"Appointment with ID {id} not found.");

        if (!await CanAccessAppointment(appointment.DoctorID, appointment.PatientID))
            return Forbid();

        return Clinic_BuisnessLayer.clsAppointment.Delete(id)
            ? Ok($"Appointment with ID {id} has been deleted.")
            : NotFound($"Appointment with ID {id} not found. no rows deleted!");
    }


    [HttpGet("{id}", Name = "GetAppointmentById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AppointmentDTO>> GetAppointmentById(int id)
    {
        if (id < 1) return BadRequest($"Not accepted ID {id}");

        var appointment = Clinic_BuisnessLayer.clsAppointment.Find(id);
        if (appointment == null) return NotFound($"Appointment with ID {id} not found.");

        if (!await CanAccessAppointment(appointment.DoctorID, appointment.PatientID))
            return Forbid();

        return Ok(appointment.ADTO);
    }


    [HttpPut("{id}", Name = "UpdateAppointment")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AppointmentDTO>> UpdateAppointment(int id, AppointmentDTO updatedAppointment)
    {
        if (updatedAppointment == null || id < 1 ||
            updatedAppointment.PatientID <= 0 || updatedAppointment.DoctorID <= 0 || updatedAppointment.AppointmentID <= 0)
            return BadRequest("Invalid Appointment data.");

        var appointment = Clinic_BuisnessLayer.clsAppointment.Find(id);
        if (appointment == null) return NotFound($"Appointment with ID {id} not found.");


        if (!await CanAccessAppointment(appointment.DoctorID, appointment.PatientID) ||
            !await CanAccessAppointment(updatedAppointment.DoctorID, updatedAppointment.PatientID))
            return Forbid();

        appointment.DoctorID = updatedAppointment.DoctorID;
        appointment.PatientID = updatedAppointment.PatientID;
        appointment.PaymentID = updatedAppointment.PaymentID;
        appointment.MedicalRecordID = updatedAppointment.MedicalRecordID;
        appointment.AppointmentDateAndTime = updatedAppointment.AppointmentDateAndTime;
        appointment.StatusID = updatedAppointment.StatusID;

        return appointment.Save() ? Ok(appointment.ADTO) : BadRequest("Invalid Appointment data.");
    }



    [HttpGet("{PatientID},{DoctorID}", Name = "IsActiveAppointmentExiste")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<bool>> IsActiveAppointmentExiste(int PatientID, int DoctorID)
    {
        if (PatientID < 1 || DoctorID < 1)
            return BadRequest($"Not accepted PatientID {PatientID} OR DoctorID {DoctorID}");

        if (!await CanAccessAppointment(DoctorID, PatientID))
            return Forbid();

        return Ok(Clinic_BuisnessLayer.clsAppointment.IsActiveAppointmentExisteByPatientIDAndDoctorID(PatientID, DoctorID));
    }
}