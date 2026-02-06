using CourseApi2.Data;
using CourseApi2.DTO;
using CourseApi2.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace CourseApi2.Controllers
{
    [ApiController]
    [Route("/api/")]
    public class AuthController: ControllerBase
    {
        private readonly CourseApi2DbContext _context;
        private readonly IConfiguration _config;

        public AuthController(CourseApi2DbContext context,IConfiguration configuration)
        {
            _context = context;
            _config = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            string passwordHashed;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(request.Password);
                byte[] hashbytes = sha256.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                foreach(byte b in hashbytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                passwordHashed = sb.ToString();
            }

            var User = _context.Users.FirstOrDefault(u => u.Email == request.Email);

            if (User == null || User.PasswordHash != passwordHashed) return Unauthorized("username atau password salah");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, User.Id.ToString()),
                new Claim(ClaimTypes.Email, User.Email),
                new Claim(ClaimTypes.Name, User.Name),
                new Claim(ClaimTypes.Role, User.Role),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var rawtoken = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddDays(7),
                    signingCredentials: cred
                );

            var token = new JwtSecurityTokenHandler().WriteToken(rawtoken);

            return Ok(new
            {
                message = "Login Succesfully",
                data = new
                {
                    userId = User.Id,
                    username = User.Username,
                    role = User.Role,
                    token = token
                }
            });
        }


        [HttpPost("register")]
        public IActionResult Register(RegisterRequest request)
        {
            string passwordHashed;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(request.Password);
                byte[] hashbytes = sha256.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashbytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                passwordHashed = sb.ToString();
            }

            var User = _context.Users.FirstOrDefault(u => u.Email == request.Email);
            if (User != null) return Unauthorized("Email sudah ada");

            User user = new User
            {
                Username = request.Username,
                Name = request.Fullname,
                Email = request.Email,
                PasswordHash = passwordHashed,
                Role = "student"
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(new
            {
                message = "User registered successfully"
            });
        }

        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok(new
            {
                message = "Logout succesfully"
            });
        }
    }
}
