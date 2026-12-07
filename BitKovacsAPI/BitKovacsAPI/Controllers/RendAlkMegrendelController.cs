using BitKovacsAPI.Database;
using BitKovacsAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BitKovacsAPI.Controllers
{
    public class RendAlkMegrendelDTO
    {
        public int? RendId { get; set; }
        public int? AlkId { get; set; }
        public int? Mennyiseg { get; set; }
        public int? NettoAr { get; set; }
        public int? Afa { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class RendAlkMegrendelController : ControllerBase
    {
        private readonly BitKovacsContext _ctx;

        public RendAlkMegrendelController(BitKovacsContext ctx)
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

        // GET: api/<RendAlkMegrendelController>
        [Authorize]
        [HttpGet]
        public ActionResult<IEnumerable<RendAlkMegrendel>> Get()
        {
            if (User.IsInRole("Admin"))
                return Ok(_ctx.RendAlkMegrendel.Include(x => x.Alkatresz).ToList());

            var currentId = GetCurrentUserId();
            if (currentId == null)
                return Forbid();

            return Ok(_ctx.RendAlkMegrendel
                          .Include(x => x.Alkatresz)
                          .Where(x => x.Rendeles != null && x.Rendeles.FelhasznaloId == currentId.Value)
                          .ToList());
        }

        // GET api/<RendAlkMegrendelController>/1/2
        [Authorize]
        [HttpGet("{rendId}/{alkId}")]
        public ActionResult<RendAlkMegrendel> Get(int rendId, int alkId)
        {
            var item = _ctx.RendAlkMegrendel
                           .Include(x => x.Alkatresz)
                           .FirstOrDefault(r => r.RendId == rendId && r.AlkId == alkId);
            if (item == null)
                return NotFound();

            var rendeles = _ctx.Rendeles.Find(rendId);
            if (rendeles == null || !IsAdminOrOwner(rendeles.FelhasznaloId))
                return Forbid();

            return Ok(item);
        }

        // POST api/<RendAlkMegrendelController>
        [Authorize]
        [HttpPost]
        public ActionResult<RendAlkMegrendel> Post([FromBody] RendAlkMegrendelDTO value)
        {
            if (value.RendId == null || value.AlkId == null || value.Mennyiseg == null
                    || value.NettoAr == null || value.Afa == null)
                return BadRequest("Hibás vagy hiányzó adatok!");

            if (value.Mennyiseg.Value <= 0 || value.NettoAr.Value < 0 || value.Afa.Value < 0 || value.Afa.Value > 100)
                return BadRequest("Érvénytelen mennyiség, ár vagy ÁFA érték.");

            var rendeles = _ctx.Rendeles.Find(value.RendId.Value);
            if (rendeles == null)
                return BadRequest("A megadott rendelés nem létezik.");

            if (!IsAdminOrOwner(rendeles.FelhasznaloId))
                return Forbid();

            if (_ctx.RendAlkMegrendel.Any(r => r.RendId == value.RendId.Value && r.AlkId == value.AlkId.Value))
                return Conflict("Ez az alkatrész már szerepel a rendelésben.");

            var item = new RendAlkMegrendel
            {
                RendId = value.RendId.Value,
                AlkId = value.AlkId.Value,
                Mennyiseg = value.Mennyiseg.Value,
                NettoAr = value.NettoAr.Value,
                Afa = value.Afa.Value
            };
            _ctx.RendAlkMegrendel.Add(item);
            _ctx.SaveChanges();
            return StatusCode(201, item);
        }

        // PUT api/<RendAlkMegrendelController>/1/2
        [Authorize]
        [HttpPut("{rendId}/{alkId}")]
        public ActionResult Put(int rendId, int alkId, [FromBody] RendAlkMegrendelDTO value)
        {
            if (value.Mennyiseg == null || value.NettoAr == null || value.Afa == null)
                return BadRequest("Hibás vagy hiányzó adatok!");

            if (value.Mennyiseg.Value <= 0 || value.NettoAr.Value < 0 || value.Afa.Value < 0 || value.Afa.Value > 100)
                return BadRequest("Érvénytelen mennyiség, ár vagy ÁFA érték.");

            var item = _ctx.RendAlkMegrendel.Find(rendId, alkId);
            if (item == null)
                return NotFound();

            var rendeles = _ctx.Rendeles.Find(rendId);
            if (rendeles == null || !IsAdminOrOwner(rendeles.FelhasznaloId))
                return Forbid();

            item.Mennyiseg = value.Mennyiseg.Value;
            item.NettoAr = value.NettoAr.Value;
            item.Afa = value.Afa.Value;

            _ctx.SaveChanges();
            return NoContent();
        }

        [Authorize]
        [HttpPatch("{rendId}/{alkId}")]
        public ActionResult Patch(int rendId, int alkId, [FromBody] RendAlkMegrendelDTO value)
        {
            var item = _ctx.RendAlkMegrendel.Find(rendId, alkId);
            if (item == null)
                return NotFound();

            var rendeles = _ctx.Rendeles.Find(rendId);
            if (rendeles == null || !IsAdminOrOwner(rendeles.FelhasznaloId))
                return Forbid();

            if (value.Mennyiseg != null)
            {
                if (value.Mennyiseg.Value <= 0)
                    return BadRequest("A mennyiségnek pozitív számnak kell lennie.");
                item.Mennyiseg = value.Mennyiseg.Value;
            }

            if (value.NettoAr != null)
            {
                if (value.NettoAr.Value < 0)
                    return BadRequest("A nettó ár nem lehet negatív.");
                item.NettoAr = value.NettoAr.Value;
            }

            if (value.Afa != null)
            {
                if (value.Afa.Value < 0 || value.Afa.Value > 100)
                    return BadRequest("Az ÁFA értéke 0 és 100 között lehet.");
                item.Afa = value.Afa.Value;
            }

            _ctx.SaveChanges();
            return NoContent();
        }

        // DELETE api/<RendAlkMegrendelController>/1/2
        [Authorize]
        [HttpDelete("{rendId}/{alkId}")]
        public ActionResult Delete(int rendId, int alkId)
        {
            var item = _ctx.RendAlkMegrendel.Find(rendId, alkId);
            if (item == null)
                return NotFound();

            var rendeles = _ctx.Rendeles.Find(rendId);
            if (rendeles == null || !IsAdminOrOwner(rendeles.FelhasznaloId))
                return Forbid();

            _ctx.RendAlkMegrendel.Remove(item);
            _ctx.SaveChanges();
            return NoContent();
        }
    }
}
