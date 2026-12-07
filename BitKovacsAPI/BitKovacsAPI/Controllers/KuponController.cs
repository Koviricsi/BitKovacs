using BitKovacsAPI.Database;
using BitKovacsAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BitKovacsAPI.Controllers
{
    public class KuponDTO
    {
        public string? Kod { get; set; }
        public string? Tipus { get; set; }
        public int? KedvErtek { get; set; }
        public int? MinKosarertek { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class KuponController : ControllerBase
    {
        private readonly BitKovacsContext _ctx;

        public KuponController(BitKovacsContext ctx)
        {
            _ctx = ctx;
        }

        // GET: api/<KuponController>
        [Authorize]
        [HttpGet]
        public ActionResult<IEnumerable<Kupon>> Get()
        {
            return Ok(_ctx.Kupon.ToList());
        }

        // GET api/<KuponController>/5
        [Authorize]
        [HttpGet("{id}")]
        public ActionResult<Kupon> Get(int id)
        {
            var kupon = _ctx.Kupon.Find(id);
            if (kupon == null)
                return NotFound();
            return Ok(kupon);
        }

        // POST api/<KuponController>
        [Authorize]
        [HttpPost]
        public ActionResult<Kupon> Post([FromBody] KuponDTO value)
        {
            if (!User.IsInRole("Admin"))
                return Forbid();

            if (string.IsNullOrWhiteSpace(value.Kod) || string.IsNullOrWhiteSpace(value.Tipus)
                    || value.KedvErtek == null || value.MinKosarertek == null)
                return BadRequest("Hibás vagy hiányzó adatok!");

            var kod = value.Kod.Trim();
            var tipus = value.Tipus.Trim();

            if (tipus != "fix" && tipus != "szazalek")
                return BadRequest("A kupon típusa csak 'fix' vagy 'szazalek' lehet.");

            if (value.KedvErtek.Value <= 0)
                return BadRequest("A kedvezmény értéke pozitív szám kell legyen.");

            if (tipus == "szazalek" && value.KedvErtek.Value > 100)
                return BadRequest("Százalékos kuponnál a kedvezmény értéke legfeljebb 100 lehet.");

            if (value.MinKosarertek.Value < 0)
                return BadRequest("A minimum kosárérték nem lehet negatív.");

            if (_ctx.Kupon.Any(k => k.Kod == kod))
                return Conflict("Ez a kuponkód már létezik.");

            var kupon = new Kupon
            {
                Kod = kod,
                Tipus = tipus,
                KedvErtek = value.KedvErtek.Value,
                MinKosarertek = value.MinKosarertek.Value
            };
            _ctx.Kupon.Add(kupon);
            _ctx.SaveChanges();
            return StatusCode(201, kupon);
        }

        // PUT api/<KuponController>/5
        [Authorize]
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] KuponDTO value)
        {
            if (!User.IsInRole("Admin"))
                return Forbid();

            if (string.IsNullOrWhiteSpace(value.Kod) || string.IsNullOrWhiteSpace(value.Tipus)
                    || value.KedvErtek == null || value.MinKosarertek == null)
                return BadRequest("Hibás vagy hiányzó adatok!");

            var kupon = _ctx.Kupon.Find(id);
            if (kupon == null)
                return NotFound();

            var kod = value.Kod.Trim();
            var tipus = value.Tipus.Trim();

            if (tipus != "fix" && tipus != "szazalek")
                return BadRequest("A kupon típusa csak 'fix' vagy 'szazalek' lehet.");

            if (value.KedvErtek.Value <= 0)
                return BadRequest("A kedvezmény értéke pozitív szám kell legyen.");

            if (tipus == "szazalek" && value.KedvErtek.Value > 100)
                return BadRequest("Százalékos kuponnál a kedvezmény értéke legfeljebb 100 lehet.");

            if (value.MinKosarertek.Value < 0)
                return BadRequest("A minimum kosárérték nem lehet negatív.");

            if (_ctx.Kupon.Any(k => k.Kod == kod && k.Id != id))
                return Conflict("Ez a kuponkód már létezik.");

            kupon.Kod = kod;
            kupon.Tipus = tipus;
            kupon.KedvErtek = value.KedvErtek.Value;
            kupon.MinKosarertek = value.MinKosarertek.Value;

            _ctx.SaveChanges();
            return NoContent();
        }

        [Authorize]
        [HttpPatch("{id}")]
        public ActionResult Patch(int id, [FromBody] KuponDTO value)
        {
            if (!User.IsInRole("Admin"))
                return Forbid();

            var kupon = _ctx.Kupon.Find(id);
            if (kupon == null)
                return NotFound();

            if (value.Kod != null)
            {
                if (string.IsNullOrWhiteSpace(value.Kod))
                    return BadRequest("A kuponkód nem lehet üres.");
                var ujKod = value.Kod.Trim();
                if (_ctx.Kupon.Any(k => k.Kod == ujKod && k.Id != id))
                    return Conflict("Ez a kuponkód már létezik.");
                kupon.Kod = ujKod;
            }

            if (value.Tipus != null)
            {
                if (string.IsNullOrWhiteSpace(value.Tipus))
                    return BadRequest("A kupon típusa nem lehet üres.");
                var ujTipus = value.Tipus.Trim();
                if (ujTipus != "fix" && ujTipus != "szazalek")
                    return BadRequest("A kupon típusa csak 'fix' vagy 'szazalek' lehet.");
                kupon.Tipus = ujTipus;
            }

            if (value.KedvErtek != null)
            {
                if (value.KedvErtek.Value <= 0)
                    return BadRequest("A kedvezmény értéke pozitív szám kell legyen.");
                kupon.KedvErtek = value.KedvErtek.Value;
            }

            if (kupon.Tipus == "szazalek" && kupon.KedvErtek > 100)
                return BadRequest("Százalékos kuponnál a kedvezmény értéke legfeljebb 100 lehet.");

            if (value.MinKosarertek != null)
            {
                if (value.MinKosarertek.Value < 0)
                    return BadRequest("A minimum kosárérték nem lehet negatív.");
                kupon.MinKosarertek = value.MinKosarertek.Value;
            }

            _ctx.SaveChanges();
            return NoContent();
        }

        // DELETE api/<KuponController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (!User.IsInRole("Admin"))
                return Forbid();

            var kupon = _ctx.Kupon.Find(id);
            if (kupon == null)
                return NotFound();

            _ctx.Kupon.Remove(kupon);
            _ctx.SaveChanges();
            return NoContent();
        }
    }
}
