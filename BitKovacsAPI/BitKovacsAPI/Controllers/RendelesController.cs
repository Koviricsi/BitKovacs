using BitKovacsAPI.Database;
using BitKovacsAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BitKovacsAPI.Controllers
{
    public class RendelesDTO
    {
        public int? FelhasznaloId { get; set; }
        public int? KuponId { get; set; }
        public int? SzalCimId { get; set; }
        public int? SzamCimId { get; set; }
        public string? Statusz { get; set; }
        public int? BruttoOsszeg { get; set; }
        public int? NettoOsszeg { get; set; }
        public DateTime? RendelesDatum { get; set; }
        public string? FizetesiMod { get; set; }
        public string? SzallitasiMod { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class RendelesController : ControllerBase
    {
        private readonly BitKovacsContext _ctx;

        private static readonly string[] ErvenyesStatuszok =
        {
            "Kosár", "Leadva", "Feldolgozás alatt", "Fizetve",
            "Szállítás alatt", "Kiszállítva", "Teljesítve", "Törölve"
        };

        public RendelesController(BitKovacsContext ctx)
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

        // GET: api/<RendelesController>
        [Authorize]
        [HttpGet]
        public ActionResult<IEnumerable<Rendeles>> Get()
        {
            var query = _ctx.Rendeles
                            .Include(x => x.Kupon)
                            .Include(x => x.SzallitasiCim)
                            .Include(x => x.SzamlazasiCim);

            if (User.IsInRole("Admin"))
                return Ok(query.ToList());

            var currentId = GetCurrentUserId();
            if (currentId == null)
                return Forbid();

            return Ok(query.Where(x => x.FelhasznaloId == currentId.Value).ToList());
        }

        // GET api/<RendelesController>/5
        [Authorize]
        [HttpGet("{id}")]
        public ActionResult<Rendeles> Get(int id)
        {
            var rendeles = _ctx.Rendeles
                               .Include(x => x.Kupon)
                               .Include(x => x.SzallitasiCim)
                               .Include(x => x.SzamlazasiCim)
                               .FirstOrDefault(x => x.Id == id);
            if (rendeles == null)
                return NotFound();

            if (!IsAdminOrOwner(rendeles.FelhasznaloId))
                return Forbid();

            return Ok(rendeles);
        }

        // POST api/<RendelesController>
        [Authorize]
        [HttpPost]
        public ActionResult<Rendeles> Post([FromBody] RendelesDTO value)
        {
            if (value.FelhasznaloId == null || string.IsNullOrWhiteSpace(value.Statusz)
                    || value.BruttoOsszeg == null || value.NettoOsszeg == null)
                return BadRequest("Hibás vagy hiányzó adatok!");

            if (!IsAdminOrOwner(value.FelhasznaloId.Value))
                return Forbid();

            var statusz = value.Statusz.Trim();
            if (!ErvenyesStatuszok.Contains(statusz))
                return BadRequest("Érvénytelen rendelési státusz.");

            if (value.BruttoOsszeg.Value < 0 || value.NettoOsszeg.Value < 0 || value.BruttoOsszeg.Value < value.NettoOsszeg.Value)
                return BadRequest("Érvénytelen összeg értékek.");

            if (!_ctx.Felhasznalo.Any(f => f.Id == value.FelhasznaloId.Value))
                return BadRequest("A megadott felhasználó nem létezik.");

            var rendeles = new Rendeles
            {
                FelhasznaloId = value.FelhasznaloId.Value,
                KuponId = value.KuponId,
                SzalCimId = value.SzalCimId,
                SzamCimId = value.SzamCimId,
                Statusz = statusz,
                BruttoOsszeg = value.BruttoOsszeg.Value,
                NettoOsszeg = value.NettoOsszeg.Value,
                RendelesDatum = value.RendelesDatum,
                FizetesiMod = string.IsNullOrWhiteSpace(value.FizetesiMod) ? null : value.FizetesiMod.Trim(),
                SzallitasiMod = string.IsNullOrWhiteSpace(value.SzallitasiMod) ? null : value.SzallitasiMod.Trim()
            };

            _ctx.Rendeles.Add(rendeles);
            _ctx.SaveChanges();
            return StatusCode(201, rendeles);
        }

        // PUT api/<RendelesController>/5
        [Authorize]
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] RendelesDTO value)
        {
            if (string.IsNullOrWhiteSpace(value.Statusz) || value.BruttoOsszeg == null || value.NettoOsszeg == null)
                return BadRequest("Hibás vagy hiányzó adatok!");

            var rendeles = _ctx.Rendeles.Find(id);
            if (rendeles == null)
                return NotFound();

            if (!IsAdminOrOwner(rendeles.FelhasznaloId))
                return Forbid();

            var statusz = value.Statusz.Trim();
            if (!ErvenyesStatuszok.Contains(statusz))
                return BadRequest("Érvénytelen rendelési státusz.");

            if (value.BruttoOsszeg.Value < 0 || value.NettoOsszeg.Value < 0 || value.BruttoOsszeg.Value < value.NettoOsszeg.Value)
                return BadRequest("Érvénytelen összeg értékek.");

            if (User.IsInRole("Admin") && value.FelhasznaloId != null)
            {
                if (!_ctx.Felhasznalo.Any(f => f.Id == value.FelhasznaloId.Value))
                    return BadRequest("A megadott felhasználó nem létezik.");
                rendeles.FelhasznaloId = value.FelhasznaloId.Value;
            }

            rendeles.KuponId = value.KuponId;
            rendeles.SzalCimId = value.SzalCimId;
            rendeles.SzamCimId = value.SzamCimId;
            rendeles.Statusz = statusz;
            rendeles.BruttoOsszeg = value.BruttoOsszeg.Value;
            rendeles.NettoOsszeg = value.NettoOsszeg.Value;
            rendeles.RendelesDatum = value.RendelesDatum;
            rendeles.FizetesiMod = string.IsNullOrWhiteSpace(value.FizetesiMod) ? null : value.FizetesiMod.Trim();
            rendeles.SzallitasiMod = string.IsNullOrWhiteSpace(value.SzallitasiMod) ? null : value.SzallitasiMod.Trim();

            _ctx.SaveChanges();
            return NoContent();
        }

        [Authorize]
        [HttpPatch("{id}")]
        public ActionResult Patch(int id, [FromBody] RendelesDTO value)
        {
            var rendeles = _ctx.Rendeles.Find(id);
            if (rendeles == null)
                return NotFound();

            if (!IsAdminOrOwner(rendeles.FelhasznaloId))
                return Forbid();

            if (User.IsInRole("Admin") && value.FelhasznaloId != null)
            {
                if (value.FelhasznaloId.Value <= 0 || !_ctx.Felhasznalo.Any(f => f.Id == value.FelhasznaloId.Value))
                    return BadRequest("A megadott felhasználó nem létezik.");
                rendeles.FelhasznaloId = value.FelhasznaloId.Value;
            }

            if (value.KuponId != null)
            {
                if (value.KuponId.Value <= 0 || !_ctx.Kupon.Any(k => k.Id == value.KuponId.Value))
                    return BadRequest("A megadott kupon nem létezik.");
                rendeles.KuponId = value.KuponId.Value;
            }

            if (value.SzalCimId != null)
            {
                if (value.SzalCimId.Value <= 0 || !_ctx.Cim.Any(c => c.Id == value.SzalCimId.Value))
                    return BadRequest("A megadott szállítási cím nem létezik.");
                rendeles.SzalCimId = value.SzalCimId.Value;
            }

            if (value.SzamCimId != null)
            {
                if (value.SzamCimId.Value <= 0 || !_ctx.Cim.Any(c => c.Id == value.SzamCimId.Value))
                    return BadRequest("A megadott számlázási cím nem létezik.");
                rendeles.SzamCimId = value.SzamCimId.Value;
            }

            if (value.Statusz != null)
            {
                if (string.IsNullOrWhiteSpace(value.Statusz))
                    return BadRequest("A státusz nem lehet üres.");
                var ujStatusz = value.Statusz.Trim();
                if (!ErvenyesStatuszok.Contains(ujStatusz))
                    return BadRequest("Érvénytelen rendelési státusz.");
                rendeles.Statusz = ujStatusz;
            }

            if (value.BruttoOsszeg != null)
            {
                if (value.BruttoOsszeg.Value < 0)
                    return BadRequest("A bruttó összeg nem lehet negatív.");
                rendeles.BruttoOsszeg = value.BruttoOsszeg.Value;
            }

            if (value.NettoOsszeg != null)
            {
                if (value.NettoOsszeg.Value < 0)
                    return BadRequest("A nettó összeg nem lehet negatív.");
                rendeles.NettoOsszeg = value.NettoOsszeg.Value;
            }

            if (rendeles.BruttoOsszeg < rendeles.NettoOsszeg)
                return BadRequest("A bruttó összeg nem lehet kisebb a nettó összegnél.");

            if (value.RendelesDatum != null)
            {
                if (value.RendelesDatum.Value == default)
                    return BadRequest("Érvénytelen rendelési dátum.");
                rendeles.RendelesDatum = value.RendelesDatum.Value;
            }

            if (value.FizetesiMod != null)
                rendeles.FizetesiMod = string.IsNullOrWhiteSpace(value.FizetesiMod) ? null : value.FizetesiMod.Trim();

            if (value.SzallitasiMod != null)
                rendeles.SzallitasiMod = string.IsNullOrWhiteSpace(value.SzallitasiMod) ? null : value.SzallitasiMod.Trim();

            _ctx.SaveChanges();
            return NoContent();
        }

        // DELETE api/<RendelesController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var rendeles = _ctx.Rendeles.Find(id);
            if (rendeles == null)
                return NotFound();

            if (!IsAdminOrOwner(rendeles.FelhasznaloId))
                return Forbid();

            _ctx.Rendeles.Remove(rendeles);
            _ctx.SaveChanges();
            return NoContent();
        }
    }
}
