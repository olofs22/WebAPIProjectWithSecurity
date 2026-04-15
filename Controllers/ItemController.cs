using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPIProjectWithSecurity.Services;
using WebAPIProjectWithSecurity.Models;
using WebAPIProjectWithSecurity.DTO;

namespace WebAPIProjectWithSecurity.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ItemController : ControllerBase
    {
        private readonly ItemService _itemService;

        public ItemController (ItemService itemService)
        {
            _itemService = itemService;
        }
        [HttpGet]
        public async Task<ActionResult<List<ItemResponseDTO>>> GetAll(string? search = null)
        {
            var items = await _itemService.GetAll(search);
            return Ok(items);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ItemResponseDTO>> GetById (int id)
        {
            var item = await _itemService.GetById(id);
            return Ok(item);
        }
        [HttpPost]
        public async Task<ActionResult<ItemResponseDTO>> Create(ItemCreateDTO icDTO)
        {
            var createdItem = await _itemService.Create(icDTO);
                return CreatedAtAction(nameof(GetById), new { id = createdItem.Id }, createdItem);
        }
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ItemResponseDTO>> Update(int id, ItemUpdateDTO iuDTO)
        {
            var updatedItem = await _itemService.Update(id, iuDTO);

            if (updatedItem == null) return NotFound();

            return Ok(updatedItem);
        }
        [HttpDelete ("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            if (!await _itemService.Delete(id))
                return NotFound();
            return NoContent();
        }

    }
}
