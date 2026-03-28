using Clinic_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_BuisnessLayer
{
    public  class clsAppointmentStatus
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int StatusID { set; get; }
        public string  StatusName { set; get; }

        public AppointmentStatusDTO ASDTO
        {
            get
            {
                return (new AppointmentStatusDTO(this.StatusID, this.StatusName));
            }
        }
        public  clsAppointmentStatus(AppointmentStatusDTO ASDTO, enMode cMode = enMode.AddNew)
        {
            this.StatusID = ASDTO.StatusID;
            this.StatusName = ASDTO.StatusName;
            Mode = cMode;
        }
        public static List<AppointmentStatusDTO> GetAllAppointmentStatus()
        {
            return clsAppointmentStatusData.GetAllAppointmentStatus();
        }


        private bool _AddNewAppointmentStatus()
        {
            if (ASDTO == null || string.IsNullOrEmpty(ASDTO.StatusName))
            {
                return false;
            }
                this.StatusID =  clsAppointmentStatusData.AddNewAppointmentStatus(ASDTO);

            return (this.StatusID != -1);

        }
        private bool _UpdateAppointmentStatus()
        {
            return  clsAppointmentStatusData.UpdateAppointmentStatus(ASDTO);

        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewAppointmentStatus())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateAppointmentStatus();

            }
            return false;
        }

        public static clsAppointmentStatus Find(int AppointmentStatusID)
        {

            AppointmentStatusDTO ASDTO = clsAppointmentStatusData.GetAppointmentStatusInfoByID(AppointmentStatusID);

            if (ASDTO != null)
            {
                return new clsAppointmentStatus(ASDTO, enMode.Update);
            }
            else
                return null;
        }

        public static bool Delete(int AppointmentStatusID)
        {
            return clsAppointmentStatusData.DeleteAppointmentStatus(AppointmentStatusID);
        }



    }
    }
