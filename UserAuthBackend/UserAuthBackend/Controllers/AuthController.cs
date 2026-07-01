using Microsoft.AspNetCore.Mvc;
using Models;
using Repositories;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserRepository _userRepository;
        private readonly string _jwtKey = "BuCokGizliVeUzunBirSifrelemeAnahtaridir12345!";

        public AuthController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            int exists = await _userRepository.CheckUsernameExistsAsync(request.Username);
            if (exists > 0) return BadRequest(new { Message = "Bu kullanıcı adı zaten alınmış." });

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);
            string activationHash = Guid.NewGuid().ToString("N"); 

            await _userRepository.AddUserAsync(request.Username, hashedPassword, activationHash);

            return Ok(new { Message = "Kayıt başarılı.", ActivationHash = activationHash });
        }

        [HttpGet("verify")]
        public async Task<IActionResult> Verify([FromQuery] string hash)
        {
            bool success = await _userRepository.VerifyUserAsync(hash);
            if (!success) return BadRequest(new { Message = "Geçersiz veya kullanılmış aktifleştirme kodu." });
            return Ok(new { Message = "Hesabınız başarıyla aktifleştirildi!" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] RegisterDto request)
        {
            var user = await _userRepository.GetUserByUsernameAsync(request.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.USERS_passwordHash))
                return Unauthorized(new { Message = "Kullanıcı adı veya şifre hatalı." });

            if (user.USERS_isVerified == 0)
                return Unauthorized(new { Message = "Lütfen önce hesabınızı aktifleştirin." });

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtKey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, request.Username) }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return Ok(new { Token = tokenHandler.WriteToken(token), Message = "Giriş başarılı!" });
        }
    }
}