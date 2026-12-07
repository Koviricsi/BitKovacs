using BitKovacsAPI.Auth;
using BitKovacsAPI.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BitKovacsAPI.Controllers
{
    public class LoginDTO
    {
        public string? Email { get; set; }
        public string? Jelszo { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly BitKovacsContext _ctx;
        private readonly TokenManager _tokenManager;

        public LoginController(BitKovacsContext ctx, TokenManager tokenManager)
        {
            _ctx = ctx;
            _tokenManager = tokenManager;
        }

        [AllowAnonymous]
        [HttpPost]
        public ActionResult Login([FromBody] LoginDTO value)
        {
            var user = _ctx.Felhasznalo
                           .FirstOrDefault(x => x.Email == value.Email);
            if (user == null)
                return NotFound();
            if (string.IsNullOrEmpty(value.Jelszo))
                return BadRequest("Nincs megadva a jelszó!");
            var result = PasswordHandler.VerifyPasswordHash(value.Jelszo, user.Jelszo!);
            if (!result)
                return Unauthorized();

            var token = _tokenManager.GenerateToken(user);
            return Ok(token);
        }

        [Authorize]
        [HttpDelete]
        public ActionResult Logout()
        {
            _tokenManager.RemoveToken(Request.Headers.Authorization);
            return Ok();
        }
    }
}
