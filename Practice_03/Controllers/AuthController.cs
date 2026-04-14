using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Practice_03.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Practice_03.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _con;
        public AuthController (AppDbContext context, IConfiguration con)
        {
            _context = context;
            _con = con;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegistrationDto dto)
        {
            if( _context.Users.Any(c => c.Email == dto.Email) )
                return BadRequest("User already exist!!");

            var user = new User()
            {
                Email = dto.Email,
                PasswordHash = new PasswordHasher<User>().HashPassword(null!, dto.Password),
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok("Registration Successfully!!");
        }

        [HttpPost("Login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == dto.Email);
            if( user == null )
                return BadRequest();

            var pass = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash!, dto.Password);

            if( pass != PasswordVerificationResult.Success )
                return BadRequest();

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_con["jwt:Key"]!));

            var credential = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

            var claims = new[] {new Claim(JwtRegisteredClaimNames.Sub,user.UserId.ToString())};

            var token = new JwtSecurityToken
                (
                    issuer: _con["jwt:Issuer"],
                    audience: _con["jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(1),
                    signingCredentials: credential
                );
            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
        }
    }
}
