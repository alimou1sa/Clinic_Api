namespace Clinic_Api_Project.Requests
{
    public class clsPaymentsRequestDto
    {
        public clsPaymentsRequestDto(DateTime PaymentDate, string paymentMethod, decimal AmountPaid, string Notes)
        {
            this.PaymentDate = PaymentDate;
            this.paymentMethod = paymentMethod;
            this.AmountPaid = AmountPaid;
            this.Notes = Notes;
        }

        public DateTime PaymentDate { get; set; }
        public string paymentMethod { get; set; }
        public decimal AmountPaid { get; set; }
        public string Notes { get; set; }
    }
}
