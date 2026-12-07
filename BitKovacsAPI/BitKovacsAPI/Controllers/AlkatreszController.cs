using BitKovacsAPI.Database;
using BitKovacsAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace BitKovacsAPI.Controllers
{
    public class AlkatreszDTO
    {
        public int? KategoriaId { get; set; }
        public string? Nev { get; set; }
        public int? Keszlet { get; set; }
        public int? NettoAr { get; set; }
        public int? Afa { get; set; }
        public decimal? Pontszam { get; set; }
        public string? Adatok { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class AlkatreszController : ControllerBase
    {
        private readonly BitKovacsContext _ctx;

        public AlkatreszController(BitKovacsContext ctx)
        {
            _ctx = ctx;
        }

        // GET: api/<AlkatreszController>
        [HttpGet]
        public IEnumerable<Alkatresz> Get()
        {
            return _ctx.Alkatresz.Include(x => x.Kategoria);
        }

        // GET api/<AlkatreszController>/5
        [HttpGet("{id}")]
        public ActionResult<Alkatresz> Get(int id)
        {
            var alkatresz = _ctx.Alkatresz
                                .Include(x => x.Kategoria)
                                .FirstOrDefault(x => x.Id == id);
            if (alkatresz == null)
                return NotFound();
            return Ok(alkatresz);
        }

        // POST api/<AlkatreszController>
        [Authorize]
        [HttpPost]
        public ActionResult<Alkatresz> Post([FromBody] AlkatreszDTO value)
        {
            if (!User.IsInRole("Admin"))
                return Forbid();

            if (value.KategoriaId == null || string.IsNullOrWhiteSpace(value.Nev)
                    || value.Keszlet == null || value.NettoAr == null || value.Afa == null)
                return BadRequest("Hibás vagy hiányzó adatok!");

            if (value.Keszlet < 0 || value.NettoAr < 0 || value.Afa < 0 || value.Afa > 100)
                return BadRequest("Érvénytelen készlet, ár vagy ÁFA érték!");

            if (value.Pontszam != null && (value.Pontszam < 0 || value.Pontszam > 5))
                return BadRequest("A pontszám 0 és 5 között lehet!");

            if (!_ctx.Kategoria.Any(k => k.Id == value.KategoriaId.Value))
                return BadRequest("A megadott kategória nem létezik.");

            var adatok = string.IsNullOrWhiteSpace(value.Adatok) ? "{}" : value.Adatok.Trim();
            try
            {
                using var doc = JsonDocument.Parse(adatok);
            }
            catch
            {
                return BadRequest("Az adatok mezőnek érvényes JSON formátumúnak kell lennie.");
            }

            var alkatresz = new Alkatresz
            {
                KategoriaId = value.KategoriaId.Value,
                Nev = value.Nev.Trim(),
                Keszlet = value.Keszlet.Value,
                NettoAr = value.NettoAr.Value,
                Afa = value.Afa.Value,
                Pontszam = value.Pontszam ?? 0,
                Adatok = adatok
            };
            _ctx.Alkatresz.Add(alkatresz);
            _ctx.SaveChanges();
            return StatusCode(201, alkatresz);
        }

        // PUT api/<AlkatreszController>/5
        [Authorize]
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] AlkatreszDTO value)
        {
            if (!User.IsInRole("Admin"))
                return Forbid();

            if (value.KategoriaId == null || string.IsNullOrWhiteSpace(value.Nev)
                    || value.Keszlet == null || value.NettoAr == null || value.Afa == null
                    || string.IsNullOrWhiteSpace(value.Adatok))
                return BadRequest("Hibás vagy hiányzó adatok!");

            if (value.Keszlet < 0 || value.NettoAr < 0 || value.Afa < 0 || value.Afa > 100)
                return BadRequest("Érvénytelen készlet, ár vagy ÁFA érték!");

            if (value.Pontszam != null && (value.Pontszam < 0 || value.Pontszam > 5))
                return BadRequest("A pontszám 0 és 5 között lehet!");

            var alkatresz = _ctx.Alkatresz.Find(id);
            if (alkatresz == null)
                return NotFound();

            if (!_ctx.Kategoria.Any(k => k.Id == value.KategoriaId.Value))
                return BadRequest("A megadott kategória nem létezik.");

            var adatok = value.Adatok.Trim();
            try
            {
                using var doc = JsonDocument.Parse(adatok);
            }
            catch
            {
                return BadRequest("Az adatok mezőnek érvényes JSON formátumúnak kell lennie.");
            }

            alkatresz.KategoriaId = value.KategoriaId.Value;
            alkatresz.Nev = value.Nev.Trim();
            alkatresz.Keszlet = value.Keszlet.Value;
            alkatresz.NettoAr = value.NettoAr.Value;
            alkatresz.Afa = value.Afa.Value;
            alkatresz.Pontszam = value.Pontszam ?? alkatresz.Pontszam;
            alkatresz.Adatok = adatok;

            _ctx.SaveChanges();
            return NoContent();
        }

        [Authorize]
        [HttpPatch("{id}")]
        public ActionResult Patch(int id, [FromBody] AlkatreszDTO value)
        {
            if (!User.IsInRole("Admin"))
                return Forbid();

            var alkatresz = _ctx.Alkatresz.Find(id);
            if (alkatresz == null)
                return NotFound();

            if (value.KategoriaId != null)
            {
                if (value.KategoriaId.Value <= 0 || !_ctx.Kategoria.Any(k => k.Id == value.KategoriaId.Value))
                    return BadRequest("A megadott kategória nem létezik.");
                alkatresz.KategoriaId = value.KategoriaId.Value;
            }
            if (value.Nev != null)
            {
                if (string.IsNullOrWhiteSpace(value.Nev))
                    return BadRequest("A név nem lehet üres.");
                alkatresz.Nev = value.Nev.Trim();
            }
            if (value.Keszlet != null)
            {
                if (value.Keszlet.Value < 0)
                    return BadRequest("A készlet nem lehet negatív.");
                alkatresz.Keszlet = value.Keszlet.Value;
            }
            if (value.NettoAr != null)
            {
                if (value.NettoAr.Value < 0)
                    return BadRequest("A nettó ár nem lehet negatív.");
                alkatresz.NettoAr = value.NettoAr.Value;
            }
            if (value.Afa != null)
            {
                if (value.Afa.Value < 0 || value.Afa.Value > 100)
                    return BadRequest("Az ÁFA értéke 0 és 100 között lehet.");
                alkatresz.Afa = value.Afa.Value;
            }
            if (value.Pontszam != null)
            {
                if (value.Pontszam.Value < 0 || value.Pontszam.Value > 5)
                    return BadRequest("A pontszám 0 és 5 között lehet.");
                alkatresz.Pontszam = value.Pontszam.Value;
            }
            if (value.Adatok != null)
            {
                if (string.IsNullOrWhiteSpace(value.Adatok))
                    return BadRequest("Az adatok mező nem lehet üres.");
                var ujAdatok = value.Adatok.Trim();
                try
                {
                    using var doc = JsonDocument.Parse(ujAdatok);
                }
                catch
                {
                    return BadRequest("Az adatok mezőnek érvényes JSON formátumúnak kell lennie.");
                }
                alkatresz.Adatok = ujAdatok;
            }

            _ctx.SaveChanges();
            return NoContent();
        }

        // DELETE api/<AlkatreszController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (!User.IsInRole("Admin"))
                return Forbid();

            var alkatresz = _ctx.Alkatresz.Find(id);
            if (alkatresz == null)
                return NotFound();

            _ctx.Alkatresz.Remove(alkatresz);
            _ctx.SaveChanges();
            return NoContent();
        }
    }
}
