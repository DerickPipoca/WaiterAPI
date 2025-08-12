using AutoMapper;
using WaiterAPI.Models;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Mappings
{
    public class DishProfile : Profile
    {
        public DishProfile()
        {
            CreateMap<Dish, DishSummaryDTO>();
            CreateMap<Dish, DishDTO>()
                .ForMember(dest => dest.Orders, e => e.MapFrom(src => src.OrderDishes.Select(od => od.Order)));
            CreateMap<CreateDishDTO, Dish>();
        }
    }
}