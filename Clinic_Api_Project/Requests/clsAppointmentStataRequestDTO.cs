namespace Clinic_Api_Project.Requests
{
    public class clsAppointmentStataRequestDTO
    {


            public clsAppointmentStataRequestDTO( string StatusName)
            {

                this.StatusName = StatusName;
            }

            public string StatusName { get; set; }
        
    }
}
