using WaiterAPI.Models;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Services.Orders
{
    public interface IOrderService
    {
        Task<List<OrderSummaryDTO>> GetOrders();
        Task<OrderDTO> GetOrder(long id);
        Task<OrderDTO> PutOrder(long id, OrderPutDTO order);
        Task<OrderSummaryDTO> PostOrder(CreateOrderDTO orderDTO);
        Task<bool> DeleteOrder(long id);
    }
}