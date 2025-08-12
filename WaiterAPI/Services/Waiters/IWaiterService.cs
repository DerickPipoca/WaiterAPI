using WaiterAPI.Models;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Services.Waiters
{
    public interface IWaiterService
    {
        Task<List<WaiterSummaryDTO>> GetWaiters();
        Task<WaiterDTO> GetWaiter(long id);
        Task<WaiterDTO> PutWaiter(long id, WaiterPutDTO waiter);
        Task<WaiterDTO> PostWaiter(CreateWaiterDTO waiterDTO);
        Task<bool> DeleteWaiter(long id);
    }
}