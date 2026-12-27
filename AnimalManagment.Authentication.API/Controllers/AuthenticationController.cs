using AnimalManagment.Application.DTOs;
using AnimalManagment.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AnimalManagment.Authentication.API.Controllers
{
    [ApiController]
    [Route("api/authentication")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterRequestDto dto)
        {
            var result = await _authenticationService.RegisterAsync(dto);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login(LoginRequestDto dto)
        {
            var result = await _authenticationService.LoginAsync(dto);

            return Ok(result);
        }

    }
}
