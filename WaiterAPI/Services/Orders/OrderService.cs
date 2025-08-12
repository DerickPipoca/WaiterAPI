using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using WaiterAPI.Data;
using WaiterAPI.Exceptions;
using WaiterAPI.Models;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Services.Orders
{
    public class OrderService : IOrderService
    {
        private readonly WaiterDbContext _context;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateOrderDTO> _orderValidator;

        public OrderService(WaiterDbContext context, IMapper mapper, IValidator<CreateOrderDTO> validator)
        {
            _context = context;
            _mapper = mapper;
            _orderValidator = validator;
        }

        public async Task<List<OrderSummaryDTO>> GetOrders()
        {
            var orders = await OrderWithIncludes().ToListAsync();
            return _mapper.Map<List<OrderSummaryDTO>>(orders);
        }

        public async Task<OrderDTO> GetOrder(long id)
        {
            var order = await OrderWithIncludes().FirstOrDefaultAsync(e => e.Id == id);
            return _mapper.Map<OrderDTO>(order);
        }

        public async Task<OrderDTO> PutOrder(long id, OrderPutDTO orderDTO)
        {
            var order = await OrderWithIncludes().FirstOrDefaultAsync(e => e.Id == id);
            if (order == null)
            {
                return null;
            }

            order.Description = orderDTO.Description;
            order.WaiterId = orderDTO.WaiterId;
            order.TableId = orderDTO.TableId;

            if (orderDTO.OrderDishes != null)
            {
                var dishes = _context.OrderDishes.Where(od => od.OrderId == order.Id);
                _context.OrderDishes.RemoveRange(dishes);

                var newDishes = orderDTO.OrderDishes.Select(dish => new OrderDish
                {
                    OrderId = order.Id,
                    DishId = dish.DishId,
                    Quantity = dish.Quantity
                });

                await _context.OrderDishes.AddRangeAsync(newDishes);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await OrderExists(id))
                {
                    return null;
                }
                else
                {
                    throw;
                }
            }
            return _mapper.Map<OrderDTO>(order);
        }

        public async Task<OrderSummaryDTO> PostOrder(CreateOrderDTO orderDTO)
        {
            await CreateOrderValidator(orderDTO);

            var order = _mapper.Map<Order>(orderDTO);

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            var result = await OrderWithIncludes().FirstOrDefaultAsync(x => x.Id == order.Id);

            return _mapper.Map<OrderSummaryDTO>(result);
        }

        public async Task<bool> DeleteOrder(long id)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(e => e.Id == id);

            if (order == null)
            {
                return false;
            }

            order.Enabled = false;
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<bool> OrderExists(long id)
        {
            return await _context.Orders.AnyAsync(e => e.Id == id);
        }

        private IQueryable<Order> OrderWithIncludes()
        {
            return _context.Orders
                .Include(o => o.Waiter)
                .Include(o => o.Table)
                .Include(o => o.OrderDishes)
                    .ThenInclude(od => od.Dish);
        }

        private async Task CreateOrderValidator(CreateOrderDTO orderDTO)
        {
            var result = await _orderValidator.ValidateAsync(orderDTO);
            if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();
                throw new ErrorOnValidationException(errorMessages);
            }
        }
    }
}