using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaiterAPI.Constants;
using WaiterAPI.Models.DTOs;
using WaiterAPI.Services.Orders;

namespace WaiterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService service)
        {
            _orderService = service;
        }

        /// <summary>
        /// Retorna todas os pedidos feito pelos clientes.
        /// </summary>
        /// <returns>Lista dos pedidos</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Roles = $"{AppRoles.Admin}, {AppRoles.Manager}")]
        public async Task<ActionResult<IEnumerable<OrderSummaryDTO>>> GetOrders()
        {
            return Ok(await _orderService.GetOrders());
        }

        /// <summary>
        /// Retorna um pedido pelo seu ID.
        /// </summary>
        /// <param name="id">Id do pedido</param>
        /// <returns>Pedido</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize]
        public async Task<ActionResult<OrderDTO>> GetOrder(long id)
        {
            var order = await _orderService.GetOrder(id);

            if (order == null)
            {
                return NotFound();
            }

            return Ok(order);
        }

        /// <summary>
        /// Atualiza um pedido.
        /// </summary>
        /// <param name="id">Id do pedido</param>
        /// <param name="order">Novas informações do pedido</param>
        /// <returns>Pedido atualizado</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize]
        public async Task<IActionResult> PutOrder(long id, OrderPutDTO order)
        {
            var updatedOrder = await _orderService.PutOrder(id, order);

            if (updatedOrder == null)
            {
                return NotFound();
            }

            return Ok(updatedOrder);
        }

        /// <summary>
        /// Cria um novo pedido.
        /// </summary>
        /// <param name="order">Informações do pedido</param>
        /// <returns>Pedido Criado</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize]
        public async Task<ActionResult<OrderSummaryDTO>> PostOrder(CreateOrderDTO order)
        {
            var createdOrder = await _orderService.PostOrder(order);

            return CreatedAtAction("GetOrder", new { id = createdOrder.Id }, createdOrder);
        }

        /// <summary>
        /// Faz um soft delete de um pedido.
        /// </summary>
        /// <param name="id">Id do pedido</param>
        /// <returns>n/a</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize]
        public async Task<IActionResult> DeleteOrder(long id)
        {
            var found = await _orderService.DeleteOrder(id);

            if (!found)
                return NotFound();

            return NoContent();
        }
    }
}
