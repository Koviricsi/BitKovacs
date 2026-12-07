using BitKovacsAPI.Database;
using BitKovacsAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BitKovacsAPI.Controllers
{
    public class VelemenyDTO
    {
        public int? FelhId { get; set; }
        public int? AlkId { get; set; }
        public int? Pontszam { get; set; }
        public bool? KedvencnekJelol { get; set; }
        public DateTime? Datum { get; set; }
        public string? Szoveg { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class FelhAlkVelemenyezController : ControllerBase
    {
        private readonly BitKovacsContext _ctx;

        public FelhAlkVelemenyezController(BitKovacsContext ctx)
        {
            _ctx = ctx;
        }

        private bool IsAdminOrOwner(int userId)
        {
            if (User.IsInRole("Admin"))
                return true;
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(currentUserId, out var currentId))
                return currentId == userId;

            return false;
        }

        // GET: api/<FelhAlkVelemenyezController>
        [HttpGet]
        public IEnumerable<FelhAlkVelemenyez> Get()
        {
            return _ctx.FelhAlkVelemenyez.Include(x => x.Alkatresz);
        }

        // GET api/<FelhAlkVelemenyezController>/1/2
        [HttpGet("{felhId}/{alkId}")]
        public ActionResult<FelhAlkVelemenyez> Get(int felhId, int alkId)
        {
            var velemeny = _ctx.FelhAlkVelemenyez
                               .Include(x => x.Alkatresz)
                               .FirstOrDefault(v => v.FelhId == felhId && v.AlkId == alkId);
            if (velemeny == null)
                return NotFound();
            return Ok(velemeny);
        }

        // POST api/<FelhAlkVelemenyezController>
        [Authorize]
        [HttpPost]
        public ActionResult<FelhAlkVelemenyez> Post([FromBody] VelemenyDTO value)
        {
            if (value.FelhId == null || value.AlkId == null)
                return BadRequest("Hibás vagy hiányzó adatok!");

            if (!IsAdminOrOwner(value.FelhId.Value))
                return Forbid();

            if (value.Pontszam != null && (value.Pontszam.Value < 1 || value.Pontszam.Value > 5))
                return BadRequest("A pontszám 1 és 5 között lehet.");

            if (_ctx.FelhAlkVelemenyez.Any(v => v.FelhId == value.FelhId.Value && v.AlkId == value.AlkId.Value))
                return Conflict("Ez a felhasználó már írt véleményt ehhez az alkatrészhez.");

            var velemeny = new FelhAlkVelemenyez
            {
                FelhId = value.FelhId.Value,
                AlkId = value.AlkId.Value,
                Pontszam = value.Pontszam,
                KedvencnekJelol = value.KedvencnekJelol ?? false,
                Datum = value.Datum ?? DateTime.Now,
                Szoveg = value.Szoveg
            };
            _ctx.FelhAlkVelemenyez.Add(velemeny);
            _ctx.SaveChanges();
            return StatusCode(201, velemeny);
        }

        // PUT api/<FelhAlkVelemenyezController>/1/2
        [Authorize]
        [HttpPut("{felhId}/{alkId}")]
        public ActionResult Put(int felhId, int alkId, [FromBody] VelemenyDTO value)
        {
            if (!IsAdminOrOwner(felhId))
                return Forbid();

            if (value.Pontszam != null && (value.Pontszam.Value < 1 || value.Pontszam.Value > 5))
                return BadRequest("A pontszám 1 és 5 között lehet.");

            var velemeny = _ctx.FelhAlkVelemenyez.Find(felhId, alkId);
            if (velemeny == null)
                return NotFound();

            velemeny.Pontszam = value.Pontszam;
            velemeny.KedvencnekJelol = value.KedvencnekJelol ?? false;
            velemeny.Datum = value.Datum ?? DateTime.Now;
            velemeny.Szoveg = value.Szoveg;

            _ctx.SaveChanges();
            return NoContent();
        }

        [Authorize]
        [HttpPatch("{felhId}/{alkId}")]
        public ActionResult Patch(int felhId, int alkId, [FromBody] VelemenyDTO value)
        {
            if (!IsAdminOrOwner(felhId))
                return Forbid();

            var velemeny = _ctx.FelhAlkVelemenyez.Find(felhId, alkId);
            if (velemeny == null)
                return NotFound();

            if (value.Pontszam != null)
            {
                if (value.Pontszam.Value < 1 || value.Pontszam.Value > 5)
                    return BadRequest("A pontszám 1 és 5 között lehet.");
                velemeny.Pontszam = value.Pontszam.Value;
            }
            if (value.KedvencnekJelol != null)
                velemeny.KedvencnekJelol = value.KedvencnekJelol.Value;
            if (value.Datum != null)
                velemeny.Datum = value.Datum.Value;
            if (value.Szoveg != null)
                velemeny.Szoveg = string.IsNullOrWhiteSpace(value.Szoveg) ? null : value.Szoveg.Trim();

            _ctx.SaveChanges();
            return NoContent();
        }

        // DELETE api/<FelhAlkVelemenyezController>/1/2
        [Authorize]
        [HttpDelete("{felhId}/{alkId}")]
        public ActionResult Delete(int felhId, int alkId)
        {
            if (!IsAdminOrOwner(felhId))
                return Forbid();

            var velemeny = _ctx.FelhAlkVelemenyez.Find(felhId, alkId);
            if (velemeny == null)
                return NotFound();

            _ctx.FelhAlkVelemenyez.Remove(velemeny);
            _ctx.SaveChanges();
            return NoContent();
        }
    }
}
