using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using WaiterAPI.Data;
using WaiterAPI.Exceptions;
using WaiterAPI.Models;
using WaiterAPI.Models.DTOs;
using WaiterAPI.Validators.Tables;

namespace WaiterAPI.Services.Tables
{
    public class TableService : ITableService
    {
        private readonly WaiterDbContext _context;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateTableDTO> _tableValidator;

        public TableService(WaiterDbContext context, IMapper mapper, IValidator<CreateTableDTO> validator)
        {
            _context = context;
            _mapper = mapper;
            _tableValidator = validator;
        }

        public async Task<List<TableSummaryDTO>> GetTables()
        {
            var tables = await _context.Tables.ToListAsync();
            return _mapper.Map<List<TableSummaryDTO>>(tables);
        }

        public async Task<TableDTO> GetTable(long id)
        {
            var table = await TableWithIncludes().FirstOrDefaultAsync(e => e.Id == id);
            return _mapper.Map<TableDTO>(table);
        }

        public async Task<TableDTO> PutTable(long id, TablePutDTO tableDTO)
        {
            var table = await TableWithIncludes().FirstOrDefaultAsync(e => e.Id == id);
            if (table == null)
            {
                return null;
            }

            table.TableNum = tableDTO.TableNum;
            table.GuestMax = tableDTO.GuestMax;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await TableExists(id))
                {
                    return null;
                }
                else
                {
                    throw;
                }
            }

            return _mapper.Map<TableDTO>(table);
        }

        public async Task<TableDTO> PostTable(CreateTableDTO tableDTO)
        {
            await CreateTableValidator(tableDTO);

            var table = _mapper.Map<Table>(tableDTO);

            _context.Tables.Add(table);
            await _context.SaveChangesAsync();

            return _mapper.Map<TableDTO>(table);
        }

        public async Task<bool> DeleteTable(long id)
        {
            var table = await _context.Tables.FirstOrDefaultAsync(e => e.Id == id);

            if (table == null)
            {
                return false;
            }

            table.Enabled = false;
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<bool> TableExists(long id)
        {
            return await _context.Tables.AnyAsync(e => e.Id == id);
        }

        private IQueryable<Table> TableWithIncludes()
        {
            return _context.Tables
                .Include(o => o.Orders)
                    .ThenInclude(w => w.Waiter);
        }

        private async Task CreateTableValidator(CreateTableDTO tableDTO)
        {
            var result = await _tableValidator.ValidateAsync(tableDTO);
            if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();
                throw new ErrorOnValidationException(errorMessages);
            }
        }
    }
}