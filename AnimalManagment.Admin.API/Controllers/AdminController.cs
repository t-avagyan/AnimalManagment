using AnimalManagment.Application.DTOs;
using AnimalManagment.Application.Interfaces;
using AnimalManagment.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnimalManagment.Admin.API.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto dto)
        {
            var response = await _adminService.RegisterAsync(dto);

            return await ForwardResponseAsync(response);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            var response = await _adminService.LoginAsync(dto);

            return await ForwardResponseAsync(response);
        }

        [Authorize]
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var token = Request.Headers.Authorization.ToString()
                .Replace("Bearer ", "");

            var response = await _adminService.GetUsersAsync(token);

            return await ForwardResponseAsync(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            var token = Request.Headers.Authorization.ToString()
                .Replace("Bearer ", "");

            var response = await _adminService.GetUserByIdAsync(id, token);

            return await ForwardResponseAsync(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(
            string id,
            UpdateUserRequestDto dto)
        {
            var token = Request.Headers.Authorization.ToString()
                .Replace("Bearer ", "");

            var response = await _adminService.UpdateUserAsync(id, dto, token);

            return await ForwardResponseAsync(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var token = Request.Headers.Authorization.ToString()
                .Replace("Bearer ", "");

            var response = await _adminService.DeleteUserAsync(id, token);

            return await ForwardResponseAsync(response);
        }

        [HttpGet("animals")]
        public async Task<IActionResult> GetAnimals(
            [FromQuery] AnimalQueryParameters queryParameters)
        {
            var request = new ServiceRequestDto
            {
                RequestType = RequestType.GetAnimals,
                QueryParameters = queryParameters
            };

            var response = await _adminService.ProcessRequestAsync(request);

            return await ForwardResponseAsync(response);
        }

        [HttpGet("animals/{id:int}")]
        public async Task<IActionResult> GetAnimalById(int id)
        {
            var request = new ServiceRequestDto
            {
                RequestType = RequestType.GetAnimalById,
                AnimalId = id
            };

            var response = await _adminService.ProcessRequestAsync(request);

            return await ForwardResponseAsync(response);
        }

        [Authorize(Roles = "Admin, User")]
        [HttpPost("animals")]
        public async Task<IActionResult> AddAnimal(CreateAnimalDto dto)
        {
            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var request = new ServiceRequestDto
            {
                RequestType = RequestType.AddAnimal,
                CreateAnimal = dto,
                CreatedByUserId = userId
            };

            var response = await _adminService.ProcessRequestAsync(request);

            return await ForwardResponseAsync(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("animals/{id:int}")]
        public async Task<IActionResult> UpdateAnimal(
            int id,
            UpdateAnimalDto dto)
        {
            var request = new ServiceRequestDto
            {
                RequestType = RequestType.UpdateAnimal,
                AnimalId = id,
                UpdateAnimal = dto
            };

            var response = await _adminService.ProcessRequestAsync(request);

            return await ForwardResponseAsync(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("animals/{id:int}/close")]
        public async Task<IActionResult> CloseAnimal(
            int id,
            CloseAnimalDto dto)
        {
            var request = new ServiceRequestDto
            {
                RequestType = RequestType.CloseAnimal,
                AnimalId = id,
                CloseAnimal = dto
            };

            var response = await _adminService.ProcessRequestAsync(request);

            return await ForwardResponseAsync(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("animals/{id:int}/reopen")]
        public async Task<IActionResult> ReopenAnimal(int id, CloseAnimalDto dto)
        {
            var request = new ServiceRequestDto
            {
                RequestType = RequestType.ReopenAnimal,
                AnimalId = id,
                CloseAnimal = dto
            };

            var response = await _adminService.ProcessRequestAsync(request);

            return await ForwardResponseAsync(response);
        }

        private async Task<IActionResult> ForwardResponseAsync(
            HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();

            return new ContentResult
            {
                StatusCode = (int)response.StatusCode,
                Content = content,
                ContentType = response.Content.Headers.ContentType?.ToString()
            };
        }

        [HttpGet("enum-translations")]
        public async Task<IActionResult> GetEnumTranslations([FromQuery] int langCode)
        {
            var response = await _adminService.GetEnumTranslationsAsync(langCode);

            return await ForwardResponseAsync(response);
        }


    }
}