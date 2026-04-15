using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using WebAPIProjectWithSecurity.Data;
using WebAPIProjectWithSecurity.DTO;
using WebAPIProjectWithSecurity.Models;

namespace WebAPIProjectWithSecurity.Services
{
    public class ItemService
    {
        private readonly AppDbContext _context;
        public ItemService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<ItemResponseDTO>> GetAll(string? search = null)
        {
            var query = _context.Items
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(t => t.Name.Contains(search));
            }

            var items = await query.ToListAsync();

            return items.Select(t => new ItemResponseDTO
            {
                Name = t.Name,
                WhenAdded = t.WhenAdded
            }).ToList();
        }
        public async Task<ItemResponseDTO> GetById(int id)
        {
            var item = await _context.Items
                .FirstOrDefaultAsync(t => t.Id == id);

            if (item == null) return null;
            return new ItemResponseDTO
            {
                Id = item.Id,
                Name = item.Name,
                WhenAdded = item.WhenAdded
            };
        }
        public async Task<ItemResponseDTO> Create (ItemCreateDTO icDTO)
        {
            var item = new Item
            {
                Name = icDTO.Name,
                Id = icDTO.Id,
                WhenAdded = icDTO.WhenAdded
            };

            _context.Add(item);
            await _context.SaveChangesAsync();

            return await GetById(item.Id);
        }
        public async Task<ItemResponseDTO> Update(int id, ItemUpdateDTO iuDTO)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null) return null;

            item.Name = iuDTO.Name;

            await _context.SaveChangesAsync();

            return await GetById(item.Id);
        }
        public async Task<bool> Delete(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
                return false;

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
    
}
