using BitKovacsAPI.Auth;
using BitKovacsAPI.Database;
using BitKovacsAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BitKovacsAPI.Controllers
{
    public class FelhasznaloDTO
    {
        public string? Vezeteknev { get; set; }
        public string? Keresztnev { get; set; }
        public string? Email { get; set; }
        public string? Szerepkor { get; set; }
        public string? Jelszo { get; set; }
        public string? Telefonszam { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class FelhasznaloController : ControllerBase
    {
        private readonly BitKovacsContext _ctx;

        public FelhasznaloController(BitKovacsContext ctx)
        {
            _ctx = ctx;
        }

        private bool IsAdminOrOwner(int resourceId)
        {
            if (User.IsInRole("Admin"))
                return true;
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(currentUserId, out var currentId))
                return currentId == resourceId;

            return false;
        }

        // GET: api/<FelhasznaloController>
        [Authorize]
        [HttpGet]
        public ActionResult<IEnumerable<Felhasznalo>> Get()
        {
            if (!User.IsInRole("Admin"))
                return Forbid();
            return _ctx.Felhasznalo;
        }

        // GET api/<FelhasznaloController>/5
        [Authorize]
        [HttpGet("{id}")]
        public ActionResult<Felhasznalo> Get(int id)
        {
            if (!IsAdminOrOwner(id))
                return Forbid();

            var user = _ctx.Felhasznalo.Find(id);
            if (user == null)
                return NotFound();
            return Ok(user);
        }

        // POST api/<FelhasznaloController>
        [AllowAnonymous]
        [HttpPost]
        public ActionResult<Felhasznalo> Post([FromBody] FelhasznaloDTO value)
        {
            if (string.IsNullOrEmpty(value.Vezeteknev) || string.IsNullOrEmpty(value.Keresztnev)
                    || string.IsNullOrEmpty(value.Email) || string.IsNullOrEmpty(value.Jelszo)
                    || string.IsNullOrEmpty(value.Telefonszam))
                return BadRequest("Hibás vagy hiányzó adatok!");

            //Emailnek egyedinek kell lennie
            var storedUser = _ctx.Felhasznalo.FirstOrDefault(x => x.Email == value.Email);
            if (storedUser != null)
                return Conflict("Az email már regisztrálva van.");

            var passwordhash = PasswordHandler.CreatePasswordHash(value.Jelszo);
            var user = new Felhasznalo
            {
                Vezeteknev = value.Vezeteknev,
                Keresztnev = value.Keresztnev,
                Email = value.Email,
                Szerepkor = "User",
                Jelszo = passwordhash,
                Telefonszam = value.Telefonszam
            };

            //Admin tudjon létrehozni új admint vagy mást
            if (User.IsInRole("Admin") && !string.IsNullOrEmpty(value.Szerepkor))
                user.Szerepkor = value.Szerepkor;

            _ctx.Felhasznalo.Add(user);
            _ctx.SaveChanges();
            return StatusCode(201, new { user.Id });
        }

        // PUT api/<FelhasznaloController>/5
        [Authorize]
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] FelhasznaloDTO value)
        {
            if (string.IsNullOrEmpty(value.Vezeteknev) || string.IsNullOrEmpty(value.Keresztnev)
                    || string.IsNullOrEmpty(value.Email) || string.IsNullOrEmpty(value.Jelszo)
                    || string.IsNullOrEmpty(value.Telefonszam))
                return BadRequest("Hibás vagy hiányzó adatok!");

            if (!IsAdminOrOwner(id))
                return Forbid();

            var user = _ctx.Felhasznalo.Find(id);
            if (user == null)
                return NotFound();

            var passwordhash = PasswordHandler.CreatePasswordHash(value.Jelszo);
            user.Vezeteknev = value.Vezeteknev;
            user.Keresztnev = value.Keresztnev;
            user.Jelszo = passwordhash;
            user.Telefonszam = value.Telefonszam;

            if (User.IsInRole("Admin"))
            {
                if (_ctx.Felhasznalo.Any(x => x.Email == value.Email && x.Id != id))
                    return Conflict("Az email már regisztrálva van.");
                user.Email = value.Email;
                if (!string.IsNullOrEmpty(value.Szerepkor))
                    user.Szerepkor = value.Szerepkor;
            }

            _ctx.SaveChanges();

            return NoContent();
        }

        [Authorize]
        [HttpPatch("{id}")]
        public ActionResult Patch(int id, [FromBody] FelhasznaloDTO value)
        {
            if (!IsAdminOrOwner(id))
                return Forbid();

            var user = _ctx.Felhasznalo.Find(id);
            if (user == null)
                return NotFound();

            if (value.Vezeteknev != null)
                user.Vezeteknev = value.Vezeteknev;
            if (value.Keresztnev != null)
                user.Keresztnev = value.Keresztnev;
            if (value.Jelszo != null)
            {
                var passwordhash = PasswordHandler.CreatePasswordHash(value.Jelszo);
                user.Jelszo = passwordhash;
            }
            if (value.Telefonszam != null)
                user.Telefonszam = value.Telefonszam;

            if (User.IsInRole("Admin"))
            {
                if (value.Email != null)
                {
                    if (_ctx.Felhasznalo.Any(x => x.Email == value.Email && x.Id != id))
                        return Conflict("Az email már regisztrálva van.");
                    user.Email = value.Email;
                }
                if (value.Szerepkor != null)
                    user.Szerepkor = value.Szerepkor;
            }

            _ctx.SaveChanges();

            return NoContent();
        }

        // DELETE api/<FelhasznaloController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (!IsAdminOrOwner(id))
                return Forbid();

            var user = _ctx.Felhasznalo.Find(id);
            if (user == null)
                return NotFound();

            _ctx.Felhasznalo.Remove(user);
            _ctx.SaveChanges();

            return NoContent();
        }
    }
}
