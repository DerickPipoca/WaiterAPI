using WaiterAPI.Models;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Services.Tables
{
    public interface ITableService
    {
        Task<List<TableSummaryDTO>> GetTables();
        Task<TableDTO> GetTable(long id);
        Task<TableDTO> PutTable(long id, TablePutDTO table);
        Task<TableDTO> PostTable(CreateTableDTO TableDTO);
        Task<bool> DeleteTable(long id);
    }
}