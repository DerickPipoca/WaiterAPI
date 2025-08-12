using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaiterAPI.Constants;
using WaiterAPI.Models.DTOs;
using WaiterAPI.Services.Tables;

namespace WaiterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TableController : ControllerBase
    {
        private readonly ITableService _tableService;

        public TableController(ITableService service)
        {
            _tableService = service;
        }

        /// <summary>
        /// Retorna todas as mesas.
        /// </summary>
        /// <returns>Lista de todas as mesas</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Roles = $"{AppRoles.Admin}, {AppRoles.Manager}")]
        public async Task<ActionResult<IEnumerable<TableSummaryDTO>>> GetTables()
        {
            return Ok(await _tableService.GetTables());
        }

        /// <summary>
        /// Retorna uma mesa pelo seu ID.
        /// </summary>
        /// <param name="id">ID da mesa</param>
        /// <returns>Mesa</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize]
        public async Task<ActionResult<TableDTO>> GetTable(long id)
        {
            var table = await _tableService.GetTable(id);

            if (table == null)
            {
                return NotFound();
            }

            return Ok(table);
        }

        /// <summary>
        /// Atualiza uma mesa.
        /// </summary>
        /// <param name="id">ID da mesa</param>
        /// <param name="table">Novas informações da mesa</param>
        /// <returns>Mesa atualizada</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Roles = $"{AppRoles.Admin}, {AppRoles.Manager}")]
        public async Task<IActionResult> PutTable(long id, TablePutDTO table)
        {

            var updatedTable = await _tableService.PutTable(id, table);

            if (updatedTable == null)
            {
                return NotFound();
            }

            return Ok(updatedTable);
        }

        /// <summary>
        /// Cria uma nova mesa.
        /// </summary>
        /// <param name="table">Informações da mesa</param>
        /// <returns>Mesa criada</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Roles = $"{AppRoles.Admin}")]
        public async Task<ActionResult<TableDTO>> PostTable(CreateTableDTO table)
        {
            var createdTable = await _tableService.PostTable(table);

            return CreatedAtAction("GetTable", new { id = createdTable.Id }, createdTable);
        }

        /// <summary>
        /// Faz um soft delete de uma mesa.
        /// </summary>
        /// <param name="id">Id da mesa deletada</param>
        /// <returns>n/a</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Roles = $"{AppRoles.Admin}, {AppRoles.Manager}")]
        public async Task<IActionResult> DeleteTable(long id)
        {
            var found = await _tableService.DeleteTable(id);

            if (!found)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
