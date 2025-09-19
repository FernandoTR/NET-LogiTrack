using LogiTrack.Data;
using LogiTrack.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace LogiTrack.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly LogiTrackContext _context;
    private readonly IMemoryCache _cache;

    public InventoryController(LogiTrackContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    // GET: api/inventory
    [Authorize] // cualquier usuario autenticado
    [HttpGet]
    public async Task<ActionResult<IEnumerable<InventoryItem>>> GetInventory()
    {
        // Clave para cache
        string cacheKey = "inventoryList";
        if (!_cache.TryGetValue(cacheKey, out List<InventoryItem> inventory))
        {
            // Si no está en cache, lo traemos de la DB
            inventory = await _context.InventoryItems.AsNoTracking().ToListAsync();

            // Opciones de expiración de cache
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(30)) // se renueva cada 30s
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(1)); // se elimina después de 1 min

            _cache.Set(cacheKey, inventory, cacheOptions);
        }

        return inventory;
    }

    // POST: api/inventory
    [Authorize(Roles = "Manager")] // solo usuarios con rol Manager
    [HttpPost]
    public async Task<ActionResult<InventoryItem>> InventoryItem(InventoryItem item)
    {
        _context.InventoryItems.Add(item);
        await _context.SaveChangesAsync();

        // invalidar cache después de cambios
        _cache.Remove("inventoryList");

        return CreatedAtAction(nameof(GetInventory), new { id = item.ItemId }, item);
    }

    // DELETE: api/inventory/{id}
    [Authorize(Roles = "Manager")] // solo usuarios con rol Manager
    [HttpDelete("{id}")]
    public async Task<IActionResult> InventoryItem(int id)
    {
        var item = await _context.InventoryItems.FindAsync(id);
        if (item == null)
        {
            return NotFound(new { message = $"Inventory item with ID {id} not found" });
        }

        _context.InventoryItems.Remove(item);
        await _context.SaveChangesAsync();

        // invalidar cache después de cambios
        _cache.Remove("inventoryList");

        return NoContent();
    }
}
