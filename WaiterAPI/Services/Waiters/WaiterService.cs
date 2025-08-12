using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using WaiterAPI.Data;
using WaiterAPI.Exceptions;
using WaiterAPI.Models;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Services.Waiters
{
    public class WaiterService : IWaiterService
    {
        private readonly WaiterDbContext _context;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateWaiterDTO> _waiterValidator;

        public WaiterService(WaiterDbContext context, IMapper mapper, IValidator<CreateWaiterDTO> validator)
        {
            _context = context;
            _mapper = mapper;
            _waiterValidator = validator;
        }

        public async Task<List<WaiterSummaryDTO>> GetWaiters()
        {
            var waiters = await _context.Waiters.ToListAsync();
            return _mapper.Map<List<WaiterSummaryDTO>>(waiters);
        }

        public async Task<WaiterDTO> GetWaiter(long id)
        {
            var waiter = await WaiterWithIncludes().FirstOrDefaultAsync(e => e.Id == id);
            return _mapper.Map<WaiterDTO>(waiter);
        }

        public async Task<WaiterDTO> PutWaiter(long id, WaiterPutDTO waiterDTO)
        {
            var waiter = await _context.Waiters.FirstOrDefaultAsync(e => e.Id == id);
            if (waiter == null)
            {
                return null;
            }

            waiter.Name = waiterDTO.Name;
            waiter.Phone = waiterDTO.Phone;
            waiter.Salary = waiterDTO.Salary;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await WaiterExists(id))
                {
                    return null;
                }
                else
                {
                    throw;
                }
            }

            return _mapper.Map<WaiterDTO>(waiter);
        }

        public async Task<WaiterDTO> PostWaiter(CreateWaiterDTO waiterDTO)
        {
            await CreateWaiterValidator(waiterDTO);

            var waiter = _mapper.Map<Waiter>(waiterDTO);

            _context.Waiters.Add(waiter);
            await _context.SaveChangesAsync();

            return _mapper.Map<WaiterDTO>(waiter);
        }

        public async Task<bool> DeleteWaiter(long id)
        {
            var waiter = await _context.Waiters.FirstOrDefaultAsync(e => e.Id == id);

            if (waiter == null)
            {
                return false;
            }

            waiter.Enabled = false;
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<bool> WaiterExists(long id)
        {
            return await _context.Waiters.AnyAsync(e => e.Id == id);
        }

        private IQueryable<Waiter> WaiterWithIncludes()
        {
            return _context.Waiters
                .Include(o => o.Orders)
                    .ThenInclude(od => od.Table);
        }

        private async Task CreateWaiterValidator(CreateWaiterDTO waiterDTO)
        {
            var result = await _waiterValidator.ValidateAsync(waiterDTO);
            if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();
                throw new ErrorOnValidationException(errorMessages);
            }
        }
    }
}