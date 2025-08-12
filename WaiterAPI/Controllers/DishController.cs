using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaiterAPI.Constants;
using WaiterAPI.Models.DTOs;
using WaiterAPI.Services.Dishes;

namespace WaiterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DishController : ControllerBase
    {
        private readonly IDishService _dishService;

        public DishController(IDishService service)
        {
            _dishService = service;
        }

        /// <summary>
        /// Retorna todos os pratos.
        /// </summary>
        /// <returns>Lista dos pratos da casa.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<DishSummaryDTO>>> GetDishes([FromQuery] DishQueryDTO dishQueryDTO)
        {
            return Ok(await _dishService.GetDishes(dishQueryDTO));
        }

        /// <summary>
        /// Retorna um prato pelo seu ID.
        /// </summary>
        /// <param name="id">Id do prato</param>
        /// <returns>Prato da casa</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [AllowAnonymous]
        public async Task<ActionResult<DishDTO>> GetDish(long id)
        {
            var dish = await _dishService.GetDish(id);

            if (dish == null)
            {
                return NotFound();
            }

            return Ok(dish);
        }

        /// <summary>
        /// Atualiza um prato da casa.
        /// </summary>
        /// <param name="id">Id do prato</param>
        /// <param name="dish">Novas informações do prato</param>
        /// <returns>Prato atualizado</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Roles = $"{AppRoles.Admin}, {AppRoles.Manager}")]
        public async Task<IActionResult> PutDish(long id, [FromBody] DishPutDTO dish)
        {
            var updatedDish = await _dishService.PutDish(id, dish);

            if (updatedDish == null)
            {
                return NotFound();
            }

            return Ok(updatedDish);
        }

        /// <summary>
        /// Cria um novo prato para a lista de pratos.
        /// </summary>
        /// <param name="dish">Informações do prato</param>
        /// <returns>Prato criado</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Roles = $"{AppRoles.Admin}, {AppRoles.Manager}")]
        public async Task<ActionResult<DishDTO>> PostDish([FromBody] CreateDishDTO dish)
        {
            var createdDish = await _dishService.PostDish(dish);

            return CreatedAtAction("GetDish", new { id = createdDish.Id }, createdDish);
        }

        /// <summary>
        /// Faz um soft delete de um prato pelo seu Id.
        /// </summary>
        /// <param name="id">Id do prato</param>
        /// <returns>n/a</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Roles = $"{AppRoles.Admin}, {AppRoles.Manager}")]
        public async Task<IActionResult> DeleteDish(long id)
        {
            var found = await _dishService.DeleteDish(id);

            if (!found)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}