using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ImarRuhsatTakip.Api.Data;
using ImarRuhsatTakip.Api.Models;
using ImarRuhsatTakip.Api.Enums;
using ImarRuhsatTakip.Api.Services;
using Microsoft.AspNetCore.Authorization;

namespace ImarRuhsatTakip.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasvuruController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly LogService _log;

        public BasvuruController(ApplicationDbContext db, LogService log)
        {
            _db = db;
            _log = log;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Basvurular.Include(b => b.Vatandas).AsNoTracking().ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var entity = await _db.Basvurular.Include(b => b.Vatandas).FirstOrDefaultAsync(x => x.BasvuruId == id);
            return entity is null ? NotFound() : Ok(entity);
        }

        [HttpPost]
        [Authorize]
        public IActionResult Create(Basvuru basvuru)
        {
            _db.Basvurular.Add(basvuru);
            _db.SaveChanges();

            // ✅ Log ekle
            _log.Kaydet("Yeni Başvuru", $"ParselNo={basvuru.ParselNo}, BasvuruId={basvuru.BasvuruId}");

            return Ok(basvuru);
        }

        [HttpPut("{id}/durum")]
        [Authorize(Roles = "Personel,Admin")]
        public IActionResult UpdateDurum(int id, [FromBody] BasvuruDurum yeniDurum)
        {
            var basvuru = _db.Basvurular.Find(id);
            if (basvuru == null)
                return NotFound();

            basvuru.Durum = yeniDurum;
            _db.SaveChanges();

            _log.Kaydet("Başvuru Durum Güncelleme", $"BasvuruId={id}, YeniDurum={yeniDurum}");

            return Ok(basvuru);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var basvuru = _db.Basvurular.Find(id);
            if (basvuru == null)
                return NotFound();

            _db.Basvurular.Remove(basvuru);
            _db.SaveChanges();

            // ✅ Log ekle
            _log.Kaydet("Başvuru Silme", $"BasvuruId={id}");

            return Ok("Silindi");
        }      
    }
}