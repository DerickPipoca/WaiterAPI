using AutoMapper;
using NuGet.Protocol;
using WaiterAPI.Models;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Mappings
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<Order, OrderSummaryDTO>()
                .ForMember(dest => dest.WaiterName, e => e.MapFrom(src => src.Waiter.Name))
                .ForMember(dest => dest.TableNum, e => e.MapFrom(src => src.Table.TableNum))
                .ForMember(dest => dest.TotalValue, e => e.MapFrom(src =>
                    src.OrderDishes.Sum(od => od.Dish.Price * od.Quantity)));

            CreateMap<CreateOrderDTO, OrderDTO>();

            CreateMap<DishQuantityDTO, OrderDish>();

            CreateMap<CreateOrderDTO, Order>()
                .ForMember(
                    dest => dest.OrderDishes,
                    opt => opt.MapFrom(src => src.Dishes)
                );

            CreateMap<Order, OrderDTO>()
                .ForMember(dest => dest.Waiter, e => e.MapFrom(src => src.Waiter.Name))
                .ForMember(dest => dest.TableNum, e => e.MapFrom(src => src.Table.TableNum))
                .ForMember(dest => dest.TotalValue, e => e.MapFrom(src =>
                    src.OrderDishes.Sum(od => od.Dish.Price * od.Quantity)))
                .ForMember(dest => dest.Dishes, e => e.MapFrom(src =>
                    src.OrderDishes.Select(od => new DishInfoDTO
                    {
                        Name = od.Dish.Name,
                        Price = od.Dish.Price,
                        Type = od.Dish.Type,
                        ImagePath = od.Dish.ImagePath,
                        Quantity = od.Quantity
                    }).ToList()
                ));

            CreateMap<Order, OrderInfoDTO>()
                .ForMember(dest => dest.Waiter, e => e.MapFrom(src => src.Waiter.Name))
                .ForMember(dest => dest.TableNum, e => e.MapFrom(src => src.Table.TableNum
                ));

            CreateMap<Order, OrderTableDTO>()
                .ForMember(dest => dest.Waiter, e => e.MapFrom(src => src.Waiter.Name));

            CreateMap<Order, OrderWaiterDTO>()
                .ForMember(dest => dest.TableNum, e => e.MapFrom(src => src.Table.TableNum
                ));
        }
    }
}