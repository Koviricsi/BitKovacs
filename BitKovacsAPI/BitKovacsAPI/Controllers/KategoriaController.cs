using BitKovacsAPI.Database;
using BitKovacsAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BitKovacsAPI.Controllers
{
    public class KategoriaDTO
    {
        public int? SzuloId { get; set; }
        public string? Nev { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class KategoriaController : ControllerBase
    {
        private readonly BitKovacsContext _ctx;

        public KategoriaController(BitKovacsContext ctx)
        {
            _ctx = ctx;
        }

        // GET: api/<KategoriaController>
        [HttpGet]
        public IEnumerable<Kategoria> Get()
        {
            return _ctx.Kategoria.Include(x => x.Szulo);
        }

        // GET api/<KategoriaController>/5
        [HttpGet("{id}")]
        public ActionResult<Kategoria> Get(int id)
        {
            var kategoria = _ctx.Kategoria
                                .Include(x => x.Szulo)
                                .FirstOrDefault(x => x.Id == id);
            if (kategoria == null)
                return NotFound();
            return Ok(kategoria);
        }

        // POST api/<KategoriaController>
        [Authorize]
        [HttpPost]
        public ActionResult<Kategoria> Post([FromBody] KategoriaDTO value)
        {
            if (!User.IsInRole("Admin"))
                return Forbid();

            if (string.IsNullOrWhiteSpace(value.Nev))
                return BadRequest("A kategória neve nem lehet üres.");

            if (value.SzuloId != null && !_ctx.Kategoria.Any(k => k.Id == value.SzuloId.Value))
                return BadRequest("A megadott szülő kategória nem létezik.");

            var kategoria = new Kategoria
            {
                SzuloId = value.SzuloId,
                Nev = value.Nev.Trim()
            };
            _ctx.Kategoria.Add(kategoria);
            _ctx.SaveChanges();
            return StatusCode(201, kategoria);
        }

        // PUT api/<KategoriaController>/5
        [Authorize]
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] KategoriaDTO value)
        {
            if (!User.IsInRole("Admin"))
                return Forbid();

            if (string.IsNullOrWhiteSpace(value.Nev))
                return BadRequest("A kategória neve nem lehet üres.");

            var kategoria = _ctx.Kategoria.Find(id);
            if (kategoria == null)
                return NotFound();

            if (value.SzuloId == id)
                return BadRequest("Egy kategória nem lehet saját magának a szülője.");

            if (value.SzuloId != null && !_ctx.Kategoria.Any(k => k.Id == value.SzuloId.Value))
                return BadRequest("A megadott szülő kategória nem létezik.");

            kategoria.SzuloId = value.SzuloId;
            kategoria.Nev = value.Nev.Trim();
            _ctx.SaveChanges();
            return NoContent();
        }

        [Authorize]
        [HttpPatch("{id}")]
        public ActionResult Patch(int id, [FromBody] KategoriaDTO value)
        {
            if (!User.IsInRole("Admin"))
                return Forbid();

            var kategoria = _ctx.Kategoria.Find(id);
            if (kategoria == null)
                return NotFound();

            if (value.SzuloId != null)
            {
                if (value.SzuloId.Value <= 0)
                    return BadRequest("Érvénytelen szülő kategória azonosító.");
                if (value.SzuloId.Value == id)
                    return BadRequest("Egy kategória nem lehet saját magának a szülője.");
                if (!_ctx.Kategoria.Any(k => k.Id == value.SzuloId.Value))
                    return BadRequest("A megadott szülő kategória nem létezik.");
                kategoria.SzuloId = value.SzuloId.Value;
            }

            if (value.Nev != null)
            {
                if (string.IsNullOrWhiteSpace(value.Nev))
                    return BadRequest("A kategória neve nem lehet üres.");
                kategoria.Nev = value.Nev.Trim();
            }

            _ctx.SaveChanges();
            return NoContent();
        }

        // DELETE api/<KategoriaController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (!User.IsInRole("Admin"))
                return Forbid();

            var kategoria = _ctx.Kategoria.Find(id);
            if (kategoria == null)
                return NotFound();

            _ctx.Kategoria.Remove(kategoria);
            _ctx.SaveChanges();
            return NoContent();
        }
    }
}
