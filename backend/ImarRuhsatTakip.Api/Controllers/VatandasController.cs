using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ImarRuhsatTakip.Api.Data;
using ImarRuhsatTakip.Api.Models;

namespace ImarRuhsatTakip.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VatandasController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public VatandasController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Vatandaslar.AsNoTracking().ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var entity = await _db.Vatandaslar.FindAsync(id);
            return entity is null ? NotFound() : Ok(entity);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Vatandas dto)
        {
            _db.Vatandaslar.Add(dto);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = dto.VatandasId }, dto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Vatandas dto)
        {
            var entity = await _db.Vatandaslar.FindAsync(id);
            if (entity is null) return NotFound();
            entity.TcNo = dto.TcNo;
            entity.Ad = dto.Ad;
            entity.Soyad = dto.Soyad;
            entity.Telefon = dto.Telefon;
            entity.Email = dto.Email;
            await _db.SaveChangesAsync();
            return Ok(entity);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Vatandaslar.FindAsync(id);
            if (entity is null) return NotFound();
            _db.Vatandaslar.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}