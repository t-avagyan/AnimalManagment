using AnimalManagment.Application.DTOs;
using AnimalManagment.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AnimalManagment.API.Controllers
{
    [ApiController]
    [Route("api/animals")]
    public class AnimalController : ControllerBase
    {
        private readonly IAnimalService _animalService;

        public AnimalController(IAnimalService animalService)
        {
            _animalService = animalService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] AnimalQueryParameters queryParameters)
        {
            var animals = await _animalService.GetAllAsync(queryParameters);

            return Ok(animals);
        }

        [HttpGet("{id:int}", Name = "GetAnimalById")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var animal = await _animalService.GetByIdAsync(id);
            return Ok(animal);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAnimalDto dto)
        {
            var animal = await _animalService.CreateAsync(dto);

            return CreatedAtRoute(
                "GetAnimalById",
                new { id = animal.Id },
                animal
            );
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, UpdateAnimalDto dto)
        {
            var animal = await _animalService.UpdateAsync(id, dto);

            return Ok(animal);

        }

        [HttpPatch("{id:int}/close")]
        public async Task<IActionResult> Close(int id, [FromBody] CloseAnimalDto dto)
        {
            await _animalService.CloseAsync(id, dto);
            return NoContent();
        }

        [HttpPatch("{id:int}/reopen")]
        public async Task<IActionResult> ReopenAsync(int id, CloseAnimalDto dto)
        {
            var animal = await _animalService.ReopenAsync(id, dto.RowVersion);

            return Ok(animal);
        }
    }
}
