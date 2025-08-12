using AutoMapper;
using WaiterAPI.Models;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Mappings
{
    public class TableProfile : Profile
    {
        public TableProfile()
        {
            CreateMap<Table, TableSummaryDTO>();
            CreateMap<Table, TableDTO>();
            CreateMap<TableDTO, Table>();
            CreateMap<CreateTableDTO, Table>();
        }
    }
}