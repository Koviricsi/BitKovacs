using BitKovacsAPI.Database;
using BitKovacsAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BitKovacsAPI.Controllers
{
    public class KonfAlkTartalmazDTO
    {
        public int? KonfId { get; set; }
        public int? AlkId { get; set; }
        public int? Mennyiseg { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class KonfAlkTartalmazController : ControllerBase
    {
        private readonly BitKovacsContext _ctx;

        public KonfAlkTartalmazController(BitKovacsContext ctx)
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

        // GET: api/<KonfAlkTartalmazController>
        [Authorize]
        [HttpGet]
        public ActionResult<IEnumerable<KonfAlkTartalmaz>> Get()
        {
            if (User.IsInRole("Admin"))
                return Ok(_ctx.KonfAlkTartalmaz.Include(x => x.Alkatresz).ToList());

            var currentId = GetCurrentUserId();
            if (currentId == null)
                return Forbid();

            return Ok(_ctx.KonfAlkTartalmaz
                          .Include(x => x.Alkatresz)
                          .Where(x => x.Konfiguracio != null && x.Konfiguracio.FelhasznaloId == currentId.Value)
                          .ToList());
        }

        // GET api/<KonfAlkTartalmazController>/1/2
        [Authorize]
        [HttpGet("{konfId}/{alkId}")]
        public ActionResult<KonfAlkTartalmaz> Get(int konfId, int alkId)
        {
            var item = _ctx.KonfAlkTartalmaz
                           .Include(x => x.Alkatresz)
                           .FirstOrDefault(k => k.KonfId == konfId && k.AlkId == alkId);
            if (item == null)
                return NotFound();

            var konf = _ctx.Konfiguracio.Find(konfId);
            if (konf == null || !IsAdminOrOwner(konf.FelhasznaloId))
                return Forbid();

            return Ok(item);
        }

        // POST api/<KonfAlkTartalmazController>
        [Authorize]
        [HttpPost]
        public ActionResult<KonfAlkTartalmaz> Post([FromBody] KonfAlkTartalmazDTO value)
        {
            if (value.KonfId == null || value.AlkId == null || value.Mennyiseg == null)
                return BadRequest("Hibás vagy hiányzó adatok!");

            if (value.Mennyiseg.Value <= 0)
                return BadRequest("A mennyiségnek pozitív számnak kell lennie.");

            var konf = _ctx.Konfiguracio.Find(value.KonfId.Value);
            if (konf == null)
                return BadRequest("A megadott konfiguráció nem létezik.");

            if (!IsAdminOrOwner(konf.FelhasznaloId))
                return Forbid();

            if (_ctx.KonfAlkTartalmaz.Any(k => k.KonfId == value.KonfId.Value && k.AlkId == value.AlkId.Value))
                return Conflict("Ez az alkatrész már szerepel a konfigurációban.");

            var item = new KonfAlkTartalmaz
            {
                KonfId = value.KonfId.Value,
                AlkId = value.AlkId.Value,
                Mennyiseg = value.Mennyiseg.Value
            };
            _ctx.KonfAlkTartalmaz.Add(item);
            _ctx.SaveChanges();
            return StatusCode(201, item);
        }

        // PUT api/<KonfAlkTartalmazController>/1/2
        [Authorize]
        [HttpPut("{konfId}/{alkId}")]
        public ActionResult Put(int konfId, int alkId, [FromBody] KonfAlkTartalmazDTO value)
        {
            if (value.Mennyiseg == null || value.Mennyiseg.Value <= 0)
                return BadRequest("A mennyiségnek pozitív számnak kell lennie.");

            var item = _ctx.KonfAlkTartalmaz.Find(konfId, alkId);
            if (item == null)
                return NotFound();

            var konf = _ctx.Konfiguracio.Find(konfId);
            if (konf == null || !IsAdminOrOwner(konf.FelhasznaloId))
                return Forbid();

            item.Mennyiseg = value.Mennyiseg.Value;
            _ctx.SaveChanges();
            return NoContent();
        }

        [Authorize]
        [HttpPatch("{konfId}/{alkId}")]
        public ActionResult Patch(int konfId, int alkId, [FromBody] KonfAlkTartalmazDTO value)
        {
            var item = _ctx.KonfAlkTartalmaz.Find(konfId, alkId);
            if (item == null)
                return NotFound();

            var konf = _ctx.Konfiguracio.Find(konfId);
            if (konf == null || !IsAdminOrOwner(konf.FelhasznaloId))
                return Forbid();

            if (value.Mennyiseg != null)
            {
                if (value.Mennyiseg.Value <= 0)
                    return BadRequest("A mennyiségnek pozitív számnak kell lennie.");
                item.Mennyiseg = value.Mennyiseg.Value;
            }

            _ctx.SaveChanges();
            return NoContent();
        }

        // DELETE api/<KonfAlkTartalmazController>/1/2
        [Authorize]
        [HttpDelete("{konfId}/{alkId}")]
        public ActionResult Delete(int konfId, int alkId)
        {
            var item = _ctx.KonfAlkTartalmaz.Find(konfId, alkId);
            if (item == null)
                return NotFound();

            var konf = _ctx.Konfiguracio.Find(konfId);
            if (konf == null || !IsAdminOrOwner(konf.FelhasznaloId))
                return Forbid();

            _ctx.KonfAlkTartalmaz.Remove(item);
            _ctx.SaveChanges();
            return NoContent();
        }
    }
}
