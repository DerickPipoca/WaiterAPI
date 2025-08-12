using WaiterAPI.Models;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Services.Dishes
{
    public interface IDishService
    {
        Task<List<DishSummaryDTO>> GetDishes(DishQueryDTO dishQueryDTO);
        Task<DishDTO> GetDish(long id);
        Task<DishDTO> PutDish(long id, DishPutDTO dish);
        Task<DishDTO> PostDish(CreateDishDTO dishDTO);
        Task<bool> DeleteDish(long id);
    }
}