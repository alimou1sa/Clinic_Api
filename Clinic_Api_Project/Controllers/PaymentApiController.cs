using Clinic_DataAccessLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_Api_Project.Controllers
{
    [Route("api/Payment")]
    [ApiController]
    public class PaymentApiController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllPayment")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<PaymentDto>> GetAllPayment()
        {

            List<PaymentDto> Paymenmts = Clinic_BuisnessLayer.clsPayment.GetAllPayment();
            if (Paymenmts.Count == 0)
            {
                return NotFound("No Payments Found!");
            }
            return Ok(Paymenmts);
        }


        [HttpPost(Name = "AddPayment")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<PaymentDto> AddNewPayment(PaymentDto NewPaymentsDto)
        {
            //we validate the data here
            if (NewPaymentsDto == null||NewPaymentsDto.AmountPaid<=0||string.IsNullOrEmpty( NewPaymentsDto.paymentMethod))
            {
                return BadRequest("Invalid Payment data.");
            }

            Clinic_BuisnessLayer.clsPayment clsPayment = new Clinic_BuisnessLayer.clsPayment(new PaymentDto(NewPaymentsDto.PaymentID,
               NewPaymentsDto.PaymentDate, NewPaymentsDto.paymentMethod, NewPaymentsDto.AmountPaid, NewPaymentsDto.Notes));
            if (!clsPayment.Save())
            {
                return BadRequest("Invalid  Payment data.");
            }

            NewPaymentsDto.PaymentID = clsPayment.PaymentID;

            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.
            return CreatedAtRoute("GetPaymentById", new { id = NewPaymentsDto.PaymentID }, NewPaymentsDto);

        }

        [HttpGet("{id}", Name = "GetPaymentById")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<PaymentDto> GetPaymentById(int id)
        {

            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            Clinic_BuisnessLayer.clsPayment clsPayment = Clinic_BuisnessLayer.clsPayment.Find(id);

            if (clsPayment == null)
            {
                return NotFound($"Paymets with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            PaymentDto PDto = clsPayment.PDTO;


            return Ok(PDto);
        }

        [HttpPut("{id}", Name = "UpdatePayment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<PaymentDto> UpdatePayment(int id, PaymentDto updatedPaymentDto)
        {
            if (updatedPaymentDto == null || id < 1 || updatedPaymentDto.AmountPaid <= 0 || string.IsNullOrEmpty(updatedPaymentDto.paymentMethod))
            {
                return BadRequest("Invalid payment data.========");
            }



            Clinic_BuisnessLayer.clsPayment clsPayment = Clinic_BuisnessLayer.clsPayment.Find(id);



            if (clsPayment == null)
            {
                return NotFound($"Medical Record with ID {id} not found.");
            }

            clsPayment.PaymentID = updatedPaymentDto.PaymentID;
            clsPayment.PaymentDate = updatedPaymentDto.PaymentDate;
            clsPayment.paymentMethod = updatedPaymentDto.paymentMethod;
            clsPayment.AmountPaid = updatedPaymentDto.AmountPaid;
            clsPayment.Notes = updatedPaymentDto.Notes;



            if (!clsPayment.Save())
                return BadRequest("Invalid  Payment data.........");
            else

                return Ok(clsPayment.PDTO);
        }


        [HttpDelete("{id}", Name = "DeletePayment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeletePayment(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            // var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);
            // StudentDataSimulation.StudentsList.Remove(student);

            if (Clinic_BuisnessLayer.clsPayment.Delete(id))
                return Ok($"Payment with ID {id} has been deleted.");
            else
                return NotFound($"Payment with ID {id} not found. no rows deleted!");
        }


    }
}
