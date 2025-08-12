using AutoMapper;
using WaiterAPI.Models.Auth;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Mappings
{
    public class AuthProfile : Profile
    {
        public AuthProfile() => CreateMap<CreateLoginDTO, Login>();
    }
}