using ImarRuhsatTakip.Api.Data;
using ImarRuhsatTakip.Api.Models;
using ImarRuhsatTakip.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ImarRuhsatTakip.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EvrakController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly LogService _log;

        public EvrakController(ApplicationDbContext db, IWebHostEnvironment env, LogService log)
        {
            _db = db;
            _env = env;
            _log = log;
        }

        [HttpPost("upload")]
        [Authorize]
        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] int basvuruId)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Dosya seçilmedi");

            var uploads = Path.Combine(_env.ContentRootPath, "Uploads");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

            var filePath = Path.Combine(uploads, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var evrak = new Evrak
            {
                DosyaAdi = file.FileName,
                DosyaYolu = filePath,
                BasvuruId = basvuruId
            };

            _db.Evraklar.Add(evrak);
            await _db.SaveChangesAsync();

            // ✅ Log ekle
            _log.Kaydet("Evrak Yükleme", $"BaşvuruId={basvuruId}, Dosya={file.FileName}");

            return Ok(new { message = "Dosya yüklendi", evrakId = evrak.EvrakId });
        }

        [HttpGet("list/{basvuruId}")]
        [Authorize]
        public IActionResult List(int basvuruId)
        {
            var list = _db.Evraklar.Where(e => e.BasvuruId == basvuruId).ToList();

            // ✅ Log ekle
            _log.Kaydet("Evrak Listeleme", $"BaşvuruId={basvuruId}, EvrakSayisi={list.Count}");

            return Ok(list);
        }
    }
}