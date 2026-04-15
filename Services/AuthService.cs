using WebAPIProjectWithSecurity.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Linq;
namespace WebAPIProjectWithSecurity.Services
{
    public class User
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;
        private readonly List<User> _users = new()
        {
            new() { Username = "test", Password = "test", Role = "User"}
        };

        public AuthService (IConfiguration config)
        {
            _config = config;
        }
        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = _users.FirstOrDefault(x =>
            x.Username == request.Username && x.Password == request.Password);

            if (user == null) throw new UnauthorizedAccessException();

            return new LoginResponse
            {
                Token = GenerateToken(user.Username),
                Expires = DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpiryInMinutes"]))
            };
        }
        public string GenerateToken(string username)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] {new Claim(ClaimTypes.Name,
                username)}),

                Expires = DateTime.UtcNow.AddMinutes(60),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
        }


    }
}
