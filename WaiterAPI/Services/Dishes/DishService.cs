using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WaiterAPI.Data;
using WaiterAPI.Exceptions;
using WaiterAPI.Models;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Services.Dishes
{
    public class DishService : IDishService
    {
        private readonly WaiterDbContext _context;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateDishDTO> _dishValidator;

        public DishService(WaiterDbContext context, IMapper mapper, IValidator<CreateDishDTO> validator)
        {
            _context = context;
            _mapper = mapper;
            _dishValidator = validator;
        }

        public async Task<List<DishSummaryDTO>> GetDishes(DishQueryDTO dishQueryDTO)
        {
            var query = _context.Dishes.AsQueryable();

            if (!string.IsNullOrEmpty(dishQueryDTO.Name))
                query = query.Where(x => x.Name.Contains(dishQueryDTO.Name));

            var dishes = await query.ToListAsync();

            return _mapper.Map<List<DishSummaryDTO>>(dishes);
        }

        public async Task<DishDTO> GetDish(long id)
        {
            var dish = await DishesWithIncludes().FirstOrDefaultAsync(e => e.Id == id);
            return _mapper.Map<DishDTO>(dish);
        }

        public async Task<DishDTO> PutDish(long id, DishPutDTO dishDTO)
        {
            var dish = await DishesWithIncludes().FirstOrDefaultAsync(e => e.Id == id);
            if (dish == null)
            {
                return null;
            }

            dish.Name = dishDTO.Name;
            dish.Description = dishDTO.Description;
            dish.Price = dishDTO.Price;
            dish.ImagePath = dishDTO.ImagePath;
            dish.Type = dishDTO.Type;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await DishExists(id))
                {
                    return null;
                }
                else
                {
                    throw;
                }
            }

            return _mapper.Map<DishDTO>(dish);
        }

        public async Task<DishDTO> PostDish(CreateDishDTO dishDTO)
        {
            await ValidateDishCreation(dishDTO);

            var dish = _mapper.Map<Dish>(dishDTO);

            _context.Dishes.Add(dish);
            await _context.SaveChangesAsync();

            return _mapper.Map<DishDTO>(dish);
        }

        public async Task<bool> DeleteDish(long id)
        {
            var dish = await _context.Dishes.FirstOrDefaultAsync(e => e.Id == id);

            if (dish == null)
            {
                return false;
            }

            dish.Enabled = false;
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<bool> DishExists(long id)
        {
            return await _context.Dishes.AnyAsync(e => e.Id == id);
        }

        private IQueryable<Dish> DishesWithIncludes()
        {
            return _context.Dishes
                .Include(d => d.OrderDishes)
                    .ThenInclude(od => od.Order)
                        .ThenInclude(o => o.Waiter)
                .Include(d => d.OrderDishes)
                    .ThenInclude(od => od.Order)
                        .ThenInclude(o => o.Table);
        }

        private async Task ValidateDishCreation(CreateDishDTO dishDTO)
        {
            var result = await _dishValidator.ValidateAsync(dishDTO);
            if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();
                throw new ErrorOnValidationException(errorMessages);
            }
        }
    }
}