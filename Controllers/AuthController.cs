using Microsoft.AspNetCore.Mvc;
using week1.DTOS.Request;
using week1.DTOS.Response;
using week1.Services.Implementations;
using week1.Services;
using week1.Services.Interfaces;

namespace week1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthService AuthService) : ControllerBase
    {
        // student Registration 
        [HttpPost("register-student")]
        public ActionResult<string> RegisterStudent()
        {
            return Ok("Student has been registered successfully");
        }

        // instructor Registration 
        [HttpPost("register-instructor")]
        public ActionResult<string> RegisterInstructor()
        {
            return Ok("Instructor has been registered successfully");
        }

        // user Registration 
        [HttpPost("register")]
        public ActionResult<string> Register()
        {
            return Ok("User has been registered successfully");
        }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginDTOs loginDTOs)
    {
        var loginResponse = await AuthService.LoginAsync(loginDTOs);
        return loginResponse.Success ? Ok(loginResponse) : Unauthorized(loginResponse);
    }
    }
}