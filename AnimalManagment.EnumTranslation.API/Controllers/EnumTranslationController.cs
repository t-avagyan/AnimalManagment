using AnimalManagment.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AnimalManagment.EnumTranslation.API.Controllers
{
    [ApiController]
    [Route("api/enum-translations")]
    public class EnumTranslationController : ControllerBase
    {
        private readonly IEnumTranslationService _service;

        public EnumTranslationController(IEnumTranslationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetTranslations([FromQuery] int langCode)
        {
            var translations = await _service.GetTranslationsAsync(langCode);

            return Ok(translations);
        }
    }
}