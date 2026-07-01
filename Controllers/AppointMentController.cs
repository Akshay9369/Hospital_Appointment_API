using HospitalAppointment_API.DAL;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAppointment_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly AppointmentDAL _appointmentDAL;

        public AppointmentController(AppointmentDAL appointmentDAL)
        {
            _appointmentDAL = appointmentDAL;
        }

        [HttpPost("booking")]
        public IActionResult BookAppointment(
            string name,
            string phone,
            string doctor,
            DateOnly appointDate,
            string appointTime)
        {
            try
            {
                int result = _appointmentDAL.AddAppointment(
                    name,
                    phone,
                    doctor,
                    appointDate,
                    appointTime);

                if (result > 0)
                {
                    return Ok(new
                    {
                        Status = true,
                        Message = "Appointment Booked Successfully!"
                    });
                }

                return BadRequest(new
                {
                    Status = false,
                    Message = "Failed To Book Appointment."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = false,
                    Message = ex.Message
                });
            }
        }
    }
}