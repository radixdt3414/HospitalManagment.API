using HospitalManagment.API.DTOs;
using HospitalManagment.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace HospitalManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        public readonly ILoginService _loginService;
        public AuthenticationController(ILoginService loginService) { 
            _loginService = loginService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto loginRequest)
        {
            var result = await _loginService.LoginHandler(loginRequest);
            if (result != null)
                return Ok(result);
            else
                return BadRequest();
        }
    }
}