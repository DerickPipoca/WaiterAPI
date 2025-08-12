using AutoMapper;
using WaiterAPI.Models;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Mappings
{
    public class WaiterProfile : Profile
    {
        public WaiterProfile()
        {
            CreateMap<Waiter, WaiterSummaryDTO>();
            CreateMap<Waiter, WaiterDTO>();
            CreateMap<WaiterDTO, Waiter>();
            CreateMap<CreateWaiterDTO, Waiter>();
        }
    }
}