using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JotronDevChallenge.Data;
using JotronDevChallenge.Models;

namespace JotronDevChallenge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CertificatesController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public CertificatesController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // GET api/certificates
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] string? type)
        {
            var query = _db.Certificates.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c => c.CertificateNumber.Contains(search));

            if (!string.IsNullOrWhiteSpace(type))
                query = query.Where(c => c.CertificateType == type);

            return Ok(await query.ToListAsync());
        }

        // POST api/certificates
        [HttpPost]
        public async Task<IActionResult> Upload([FromForm] CertificateUploadDto dto)
        {
            if (dto.File == null || dto.File.Length == 0)
                return BadRequest("Ingen fil lastet opp.");

            // Tillatte filtyper
            var allowedTypes = new[] { ".pdf", ".jpg", ".jpeg", ".png", ".docx" };
            var ext = Path.GetExtension(dto.File.FileName).ToLower();
            if (!allowedTypes.Contains(ext))
                return BadRequest("Filtype ikke støttet.");

            // Lagre filen
            var uploadFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadFolder);
            var uniqueName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadFolder, uniqueName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await dto.File.CopyToAsync(stream);

            var cert = new Certificate
            {
                CertificateType = dto.CertificateType,
                CertificateNumber = dto.CertificateNumber,
                NotifiedBody = dto.NotifiedBody,
                DateOfIssue = dto.DateOfIssue,
                ExpiryDate = dto.ExpiryDate,
                FileName = dto.File.FileName,
                FilePath = $"/uploads/{uniqueName}",
                FileType = ext
            };

            _db.Certificates.Add(cert);
            await _db.SaveChangesAsync();

            return Ok(cert);
        }

        [HttpGet("download/{id}")]
        public async Task<IActionResult> Download(int id)
        {
            var cert = await _db.Certificates.FindAsync(id);
            if (cert == null) return NotFound();

            var filePath = Path.Combine(_env.WebRootPath, cert.FilePath.TrimStart('/'));
            if (!System.IO.File.Exists(filePath)) return NotFound("Fil ikke funnet.");

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/octet-stream", cert.FileName);
        }
    }

    public class CertificateUploadDto
    {
        public string CertificateType { get; set; } = string.Empty;
        public string CertificateNumber { get; set; } = string.Empty;
        public string NotifiedBody { get; set; } = string.Empty;
        public DateTime DateOfIssue { get; set; }
        public DateTime ExpiryDate { get; set; }
        public IFormFile? File { get; set; }
    }
}