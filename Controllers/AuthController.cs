// using Microsoft.AspNetCore.Mvc;
// using Microsoft.IdentityModel.Tokens;
// using SIMS.Data;
// using SIMS.Models;
// using System.IdentityModel.Tokens.Jwt;
// using System.Security.Claims;
// using System.Text;

// namespace SIMS.Controllers
// {
//     [ApiController]
//     [Route("api/[controller]")]
//     public class AuthController : ControllerBase
//     {
//         private readonly IConfiguration _config;
//         private readonly AppDbContext _db;

//         public AuthController(IConfiguration config, AppDbContext db)
//         {
//             _config = config;
//             _db = db;
//         }

//         [HttpPost("login")]
//         public IActionResult Login([FromBody] User login)
//         {
//             var user = _db.Users.FirstOrDefault(u =>
//                 u.Username == login.Username && u.Password == login.Password);

//             if (user == null)
//                 return Unauthorized("Invalid username or password");

//             var token = GenerateJwtToken(user.Username);
//             return Ok(new { token });
//         }

//         private string GenerateJwtToken(string username)
//         {
//             var securityKey = new SymmetricSecurityKey(
//                 Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)
//             );
//             var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

//             var claims = new[]
//             {
//                 new Claim(ClaimTypes.Name, username)
//             };

//             var token = new JwtSecurityToken(
//                 issuer: _config["Jwt:Issuer"],
//                 audience: _config["Jwt:Audience"],
//                 claims: claims,
//                 expires: DateTime.Now.AddHours(1),
//                 signingCredentials: credentials
//             );

//             return new JwtSecurityTokenHandler().WriteToken(token);
//         }
//     }
// }

using Microsoft.AspNetCore.Mvc;
using SIMS.Data;
using SIMS.Models;
using System.Linq;

namespace SIMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
                return BadRequest(new { message = "Username and Password are required" });

            var user = _context.Users.FirstOrDefault(u => 
                u.Username == request.Username && u.Password == request.Password);

            if (user == null)
                return Unauthorized(new { message = "Invalid username or password" });

            return Ok(new { message = "Login successful", userId = user.Id, username = user.Username });
        }
    }
}
