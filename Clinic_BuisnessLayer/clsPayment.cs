using Clinic_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_BuisnessLayer
{

    public  class clsPayment
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int PaymentID { set; get; }
        public DateTime PaymentDate { get; set; }
        public string paymentMethod { get; set; }
        public decimal AmountPaid { get; set; }
        public string Notes { get; set; }

        public PaymentDto PDTO
        {
            get
            {
                return (new PaymentDto(this.PaymentID, this.PaymentDate, this.paymentMethod, this.AmountPaid, this.Notes ));
            }
        }
        public clsPayment(PaymentDto PDTO, enMode cMode = enMode.AddNew)
        {
            this.PaymentID = PDTO.PaymentID;
            this.PaymentDate = PDTO.PaymentDate;
            this.paymentMethod = PDTO.paymentMethod;
            this.AmountPaid = PDTO.AmountPaid;
            this.Notes = PDTO.Notes;

            Mode = cMode;
        }
        public static List<PaymentDto> GetAllPayment()
        {
            return clsPaymentData.GetAllPayment();
        }
        private bool _AddNewPayment()
        {
            if (PDTO == null || PDTO.AmountPaid <= 0 || string.IsNullOrEmpty(PDTO.paymentMethod))
                return false;

                this.PaymentID = clsPaymentData.AddNewPayment(PDTO);

            return (this.PaymentID != -1);
        }
        private bool _UpdatePayment()
        {
            return clsPaymentData.UpdatePayment(PDTO);
        }

        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPayment())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdatePayment();

            }

            return false;
        }
        public static bool Delete(int PaymentID)
        {
            return clsPaymentData.DeletePayment(PaymentID);
        }


        public static clsPayment Find(int PaymentID)
        {

            PaymentDto PDTO = clsPaymentData.GetPaymentInfoByID(PaymentID);

            if (PDTO != null)

            {

                return new clsPayment(PDTO, enMode.Update);
            }
            else
                return null;
        }


    }
}
