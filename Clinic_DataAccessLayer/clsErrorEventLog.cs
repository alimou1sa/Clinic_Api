
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventLogHelper;
using Microsoft.IdentityModel.Abstractions;

namespace Library_Manegment_System
{
    public  class clsErrorEventLog
    {
        
        private readonly static string SourceName = "Library_DB";
        static clsErrorEventLog()
        {

            //if (!EventLog.Exists(SourceName))
            //{
            //    EventLog.CreateEventSource(SourceName, "Application");
            //}
        }


        
        public static void LogError(string ErrorMessage)
        {
            SmartEventLogger.Log(ErrorMessage);
        }
    }
}
