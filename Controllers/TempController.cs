using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TempController : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpGet("temp/admin")]
        public string GetAdmin()
        {
            return "Hello World";
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("temp/doctor")]
        public string GetDoctor()
        {
            return "Hello World";
        }
        [Authorize(Roles = "Patient")]
        [HttpGet("temp/patient")]
        public string Getpatient()
        {
            return "Hello World";
        }
        [Authorize(Roles = "Receptionist")]
        [HttpGet("temp/reciptionist")]
        public string GetReciptionist()
        {
            return "Hello World";
        }

    }
}
