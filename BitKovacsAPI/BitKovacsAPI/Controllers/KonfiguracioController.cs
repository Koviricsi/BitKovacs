using BitKovacsAPI.Database;
using BitKovacsAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BitKovacsAPI.Controllers
{
    public class KonfiguracioDTO
    {
        public int? FelhasznaloId { get; set; }
        public string? Nev { get; set; }
        public string? Leiras { get; set; }
        public DateTime? LetrehozasDatum { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class KonfiguracioController : ControllerBase
    {
        private readonly BitKovacsContext _ctx;

        public KonfiguracioController(BitKovacsContext ctx)
        {
            _ctx = ctx;
        }

        private int? GetCurrentUserId()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(currentUserId, out var currentId))
                return currentId;
            return null;
        }

        private bool IsAdminOrOwner(int userId)
        {
            if (User.IsInRole("Admin"))
                return true;
            var currentId = GetCurrentUserId();
            return currentId != null && currentId == userId;
        }

        // GET: api/<KonfiguracioController>
        [Authorize]
        [HttpGet]
        public ActionResult<IEnumerable<Konfiguracio>> Get()
        {
            if (User.IsInRole("Admin"))
                return Ok(_ctx.Konfiguracio.ToList());

            var currentId = GetCurrentUserId();
            if (currentId == null)
                return Forbid();

            return Ok(_ctx.Konfiguracio.Where(x => x.FelhasznaloId == currentId.Value).ToList());
        }

        // GET api/<KonfiguracioController>/5
        [Authorize]
        [HttpGet("{id}")]
        public ActionResult<Konfiguracio> Get(int id)
        {
            var konfiguracio = _ctx.Konfiguracio.Find(id);
            if (konfiguracio == null)
                return NotFound();

            if (!IsAdminOrOwner(konfiguracio.FelhasznaloId))
                return Forbid();

            return Ok(konfiguracio);
        }

        // POST api/<KonfiguracioController>
        [Authorize]
        [HttpPost]
        public ActionResult<Konfiguracio> Post([FromBody] KonfiguracioDTO value)
        {
            if (value.FelhasznaloId == null || string.IsNullOrWhiteSpace(value.Nev))
                return BadRequest("Hibás vagy hiányzó adatok!");

            if (!IsAdminOrOwner(value.FelhasznaloId.Value))
                return Forbid();

            if (!_ctx.Felhasznalo.Any(f => f.Id == value.FelhasznaloId.Value))
                return BadRequest("A megadott felhasználó nem létezik.");

            var konfiguracio = new Konfiguracio
            {
                FelhasznaloId = value.FelhasznaloId.Value,
                Nev = value.Nev.Trim(),
                Leiras = value.Leiras?.Trim() ?? "",
                LetrehozasDatum = value.LetrehozasDatum ?? DateTime.Now
            };
            _ctx.Konfiguracio.Add(konfiguracio);
            _ctx.SaveChanges();
            return StatusCode(201, konfiguracio);
        }

        // PUT api/<KonfiguracioController>/5
        [Authorize]
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] KonfiguracioDTO value)
        {
            if (string.IsNullOrWhiteSpace(value.Nev))
                return BadRequest("A konfiguráció neve nem lehet üres.");

            var konfiguracio = _ctx.Konfiguracio.Find(id);
            if (konfiguracio == null)
                return NotFound();

            if (!IsAdminOrOwner(konfiguracio.FelhasznaloId))
                return Forbid();

            if (User.IsInRole("Admin") && value.FelhasznaloId != null)
            {
                if (!_ctx.Felhasznalo.Any(f => f.Id == value.FelhasznaloId.Value))
                    return BadRequest("A megadott felhasználó nem létezik.");
                konfiguracio.FelhasznaloId = value.FelhasznaloId.Value;
            }

            konfiguracio.Nev = value.Nev.Trim();
            konfiguracio.Leiras = value.Leiras?.Trim() ?? "";
            konfiguracio.LetrehozasDatum = value.LetrehozasDatum ?? konfiguracio.LetrehozasDatum;

            _ctx.SaveChanges();
            return NoContent();
        }

        [Authorize]
        [HttpPatch("{id}")]
        public ActionResult Patch(int id, [FromBody] KonfiguracioDTO value)
        {
            var konfiguracio = _ctx.Konfiguracio.Find(id);
            if (konfiguracio == null)
                return NotFound();

            if (!IsAdminOrOwner(konfiguracio.FelhasznaloId))
                return Forbid();

            if (User.IsInRole("Admin") && value.FelhasznaloId != null)
            {
                if (value.FelhasznaloId.Value <= 0 || !_ctx.Felhasznalo.Any(f => f.Id == value.FelhasznaloId.Value))
                    return BadRequest("A megadott felhasználó nem létezik.");
                konfiguracio.FelhasznaloId = value.FelhasznaloId.Value;
            }

            if (value.Nev != null)
            {
                if (string.IsNullOrWhiteSpace(value.Nev))
                    return BadRequest("A konfiguráció neve nem lehet üres.");
                konfiguracio.Nev = value.Nev.Trim();
            }

            if (value.Leiras != null)
                konfiguracio.Leiras = value.Leiras.Trim();

            if (value.LetrehozasDatum != null)
            {
                if (value.LetrehozasDatum.Value == default)
                    return BadRequest("Érvénytelen létrehozási dátum.");
                konfiguracio.LetrehozasDatum = value.LetrehozasDatum.Value;
            }

            _ctx.SaveChanges();
            return NoContent();
        }

        // DELETE api/<KonfiguracioController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var konfiguracio = _ctx.Konfiguracio.Find(id);
            if (konfiguracio == null)
                return NotFound();

            if (!IsAdminOrOwner(konfiguracio.FelhasznaloId))
                return Forbid();

            _ctx.Konfiguracio.Remove(konfiguracio);
            _ctx.SaveChanges();
            return NoContent();
        }
    }
}
