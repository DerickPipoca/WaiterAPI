using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaiterAPI.Constants;
using WaiterAPI.Models;
using WaiterAPI.Models.DTOs;
using WaiterAPI.Services.Waiters;

namespace WaiterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WaiterController : ControllerBase
    {
        private readonly IWaiterService _waiterService;

        public WaiterController(IWaiterService service)
        {
            _waiterService = service;
        }

        /// <summary>
        /// Retorna todos os garçons.
        /// </summary>
        /// <returns>Lista dos garçons</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Roles = $"{AppRoles.Admin}, {AppRoles.Manager}")]
        public async Task<ActionResult<IEnumerable<WaiterSummaryDTO>>> GetWaiters()
        {
            return Ok(await _waiterService.GetWaiters());
        }

        /// <summary>
        /// Retorna um garçom pelo seu ID.
        /// </summary>
        /// <param name="id">ID do garçom</param>
        /// <returns>Garçom</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize]
        public async Task<ActionResult<WaiterDTO>> GetWaiter(long id)
        {
            var loggedWaiterID = User.FindFirstValue("WaiterId");
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (loggedWaiterID != id.ToString()
            && userRole != AppRoles.Admin
            && userRole != AppRoles.Manager)
                return Forbid();

            var waiter = await _waiterService.GetWaiter(id);

            if (waiter == null) return NotFound();

            return Ok(waiter);
        }

        /// <summary>
        /// Atualiza as informações de um garçom.
        /// </summary>
        /// <param name="id">ID do garçom</param>
        /// <param name="waiter">Novas informações do garçom</param>
        /// <returns>Garçom atualizado</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Roles = $"{AppRoles.Admin}, {AppRoles.Manager}")]
        public async Task<IActionResult> PutWaiter(long id, WaiterPutDTO waiter)
        {
            var updatedWaiter = await _waiterService.PutWaiter(id, waiter);

            if (updatedWaiter == null)
            {
                return NotFound();
            }

            return Ok(updatedWaiter);
        }

        /// <summary>
        /// Cria um novo garçom.
        /// </summary>
        /// <param name="waiter">Informações do garçom</param>
        /// <returns>Garçom criado</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Roles = $"{AppRoles.Admin}")]
        public async Task<ActionResult<Waiter>> PostWaiter(CreateWaiterDTO waiter)
        {
            var createdWaiter = await _waiterService.PostWaiter(waiter);

            return CreatedAtAction("GetWaiter", new { id = createdWaiter.Id }, createdWaiter);
        }

        /// <summary>
        /// Faz um soft delete de um garçom pelo seu ID.
        /// </summary>
        /// <param name="id">ID do garçom</param>
        /// <returns>n/a</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Roles = $"{AppRoles.Admin}, {AppRoles.Manager}")]
        public async Task<IActionResult> DeleteWaiter(long id)
        {
            var found = await _waiterService.DeleteWaiter(id);

            if (!found)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
