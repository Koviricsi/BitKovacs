using BitKovacsAPI.Database;
using BitKovacsAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BitKovacsAPI.Controllers
{
    public class CimDTO
    {
        public int? FelhId { get; set; }
        public string? Orszag { get; set; }
        public string? Telepules { get; set; }
        public string? Iranyitoszam { get; set; }
        public string? KozteruletNev { get; set; }
        public string? KozteruletTipus { get; set; }
        public string? Hazszam { get; set; }
        public string? Epulet { get; set; }
        public string? Emelet { get; set; }
        public string? Ajto { get; set; }
        public string? Adoszam { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class CimController : ControllerBase
    {
        private readonly BitKovacsContext _ctx;

        public CimController(BitKovacsContext ctx)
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

        // GET: api/<CimController>
        [Authorize]
        [HttpGet]
        public ActionResult<IEnumerable<Cim>> Get()
        {
            if (User.IsInRole("Admin"))
                return Ok(_ctx.Cim.ToList());

            var currentId = GetCurrentUserId();
            if (currentId == null)
                return Forbid();

            return Ok(_ctx.Cim.Where(x => x.FelhId == currentId.Value).ToList());
        }

        // GET api/<CimController>/5
        [Authorize]
        [HttpGet("{id}")]
        public ActionResult<Cim> Get(int id)
        {
            var cim = _ctx.Cim.Find(id);
            if (cim == null)
                return NotFound();

            if (!IsAdminOrOwner(cim.FelhId))
                return Forbid();

            return Ok(cim);
        }

        // POST api/<CimController>
        [Authorize]
        [HttpPost]
        public ActionResult<Cim> Post([FromBody] CimDTO value)
        {
            if (value.FelhId == null || string.IsNullOrWhiteSpace(value.Orszag)
                    || string.IsNullOrWhiteSpace(value.Telepules) || string.IsNullOrWhiteSpace(value.Iranyitoszam)
                    || string.IsNullOrWhiteSpace(value.KozteruletNev) || string.IsNullOrWhiteSpace(value.KozteruletTipus)
                    || string.IsNullOrWhiteSpace(value.Hazszam))
                return BadRequest("Hibás vagy hiányzó adatok!");

            if (!IsAdminOrOwner(value.FelhId.Value))
                return Forbid();

            if (!_ctx.Felhasznalo.Any(f => f.Id == value.FelhId.Value))
                return BadRequest("A megadott felhasználó nem létezik.");

            var cim = new Cim
            {
                FelhId = value.FelhId.Value,
                Orszag = value.Orszag.Trim(),
                Telepules = value.Telepules.Trim(),
                Iranyitoszam = value.Iranyitoszam.Trim(),
                KozteruletNev = value.KozteruletNev.Trim(),
                KozteruletTipus = value.KozteruletTipus.Trim(),
                Hazszam = value.Hazszam.Trim(),
                Epulet = string.IsNullOrWhiteSpace(value.Epulet) ? null : value.Epulet.Trim(),
                Emelet = string.IsNullOrWhiteSpace(value.Emelet) ? null : value.Emelet.Trim(),
                Ajto = string.IsNullOrWhiteSpace(value.Ajto) ? null : value.Ajto.Trim(),
                Adoszam = string.IsNullOrWhiteSpace(value.Adoszam) ? null : value.Adoszam.Trim()
            };

            _ctx.Cim.Add(cim);
            _ctx.SaveChanges();
            return StatusCode(201, cim);
        }

        // PUT api/<CimController>/5
        [Authorize]
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] CimDTO value)
        {
            if (string.IsNullOrWhiteSpace(value.Orszag) || string.IsNullOrWhiteSpace(value.Telepules)
                    || string.IsNullOrWhiteSpace(value.Iranyitoszam) || string.IsNullOrWhiteSpace(value.KozteruletNev)
                    || string.IsNullOrWhiteSpace(value.KozteruletTipus) || string.IsNullOrWhiteSpace(value.Hazszam))
                return BadRequest("Hibás vagy hiányzó adatok!");

            var cim = _ctx.Cim.Find(id);
            if (cim == null)
                return NotFound();

            if (!IsAdminOrOwner(cim.FelhId))
                return Forbid();

            if (User.IsInRole("Admin") && value.FelhId != null)
            {
                if (!_ctx.Felhasznalo.Any(f => f.Id == value.FelhId.Value))
                    return BadRequest("A megadott felhasználó nem létezik.");
                cim.FelhId = value.FelhId.Value;
            }

            cim.Orszag = value.Orszag.Trim();
            cim.Telepules = value.Telepules.Trim();
            cim.Iranyitoszam = value.Iranyitoszam.Trim();
            cim.KozteruletNev = value.KozteruletNev.Trim();
            cim.KozteruletTipus = value.KozteruletTipus.Trim();
            cim.Hazszam = value.Hazszam.Trim();
            cim.Epulet = string.IsNullOrWhiteSpace(value.Epulet) ? null : value.Epulet.Trim();
            cim.Emelet = string.IsNullOrWhiteSpace(value.Emelet) ? null : value.Emelet.Trim();
            cim.Ajto = string.IsNullOrWhiteSpace(value.Ajto) ? null : value.Ajto.Trim();
            cim.Adoszam = string.IsNullOrWhiteSpace(value.Adoszam) ? null : value.Adoszam.Trim();

            _ctx.SaveChanges();
            return NoContent();
        }

        [Authorize]
        [HttpPatch("{id}")]
        public ActionResult Patch(int id, [FromBody] CimDTO value)
        {
            var cim = _ctx.Cim.Find(id);
            if (cim == null)
                return NotFound();

            if (!IsAdminOrOwner(cim.FelhId))
                return Forbid();

            if (User.IsInRole("Admin") && value.FelhId != null)
            {
                if (value.FelhId.Value <= 0 || !_ctx.Felhasznalo.Any(f => f.Id == value.FelhId.Value))
                    return BadRequest("A megadott felhasználó nem létezik.");
                cim.FelhId = value.FelhId.Value;
            }

            if (value.Orszag != null)
            {
                if (string.IsNullOrWhiteSpace(value.Orszag))
                    return BadRequest("Az ország nem lehet üres.");
                cim.Orszag = value.Orszag.Trim();
            }
            if (value.Telepules != null)
            {
                if (string.IsNullOrWhiteSpace(value.Telepules))
                    return BadRequest("A település nem lehet üres.");
                cim.Telepules = value.Telepules.Trim();
            }
            if (value.Iranyitoszam != null)
            {
                if (string.IsNullOrWhiteSpace(value.Iranyitoszam))
                    return BadRequest("Az irányítószám nem lehet üres.");
                cim.Iranyitoszam = value.Iranyitoszam.Trim();
            }
            if (value.KozteruletNev != null)
            {
                if (string.IsNullOrWhiteSpace(value.KozteruletNev))
                    return BadRequest("A közterület neve nem lehet üres.");
                cim.KozteruletNev = value.KozteruletNev.Trim();
            }
            if (value.KozteruletTipus != null)
            {
                if (string.IsNullOrWhiteSpace(value.KozteruletTipus))
                    return BadRequest("A közterület típusa nem lehet üres.");
                cim.KozteruletTipus = value.KozteruletTipus.Trim();
            }
            if (value.Hazszam != null)
            {
                if (string.IsNullOrWhiteSpace(value.Hazszam))
                    return BadRequest("A házszám nem lehet üres.");
                cim.Hazszam = value.Hazszam.Trim();
            }

            if (value.Epulet != null)
                cim.Epulet = string.IsNullOrWhiteSpace(value.Epulet) ? null : value.Epulet.Trim();
            if (value.Emelet != null)
                cim.Emelet = string.IsNullOrWhiteSpace(value.Emelet) ? null : value.Emelet.Trim();
            if (value.Ajto != null)
                cim.Ajto = string.IsNullOrWhiteSpace(value.Ajto) ? null : value.Ajto.Trim();
            if (value.Adoszam != null)
                cim.Adoszam = string.IsNullOrWhiteSpace(value.Adoszam) ? null : value.Adoszam.Trim();

            _ctx.SaveChanges();
            return NoContent();
        }

        // DELETE api/<CimController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var cim = _ctx.Cim.Find(id);
            if (cim == null)
                return NotFound();

            if (!IsAdminOrOwner(cim.FelhId))
                return Forbid();

            _ctx.Cim.Remove(cim);
            _ctx.SaveChanges();
            return NoContent();
        }
    }
}
