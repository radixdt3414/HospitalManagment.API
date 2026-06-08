using HospitalManagment.API.Data;
using HospitalManagment.API.DTOs;
using HospitalManagment.API.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HospitalManagment.API.Services
{
    public class LoginService: ILoginService
    {
        private readonly IConfiguration _configuration;
        public LoginService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<LoginResponseDto> LoginHandler(LoginRequestDto command)
        {
            // TODO:
            // Fetch user from database and validate password


            var lstUser = SeedData.lstUser;
            var isExist = lstUser.Where(x => x.FirstName + "." + x.LastName == command.Username && x.Password == command.Password).Any();
            if (isExist)
            {
                var user = lstUser.Where(x => x.FirstName + "." + x.LastName == command.Username && x.Password == command.Password).FirstOrDefault();
                var expiryMinutes =
                int.Parse(_configuration["Jwt:ExpiryMinutes"]!);

                var expiresAt =
                    DateTime.UtcNow.AddMinutes(expiryMinutes);

                var claims = new List<Claim>
                {
                    // Standard Claims
                    new(JwtRegisteredClaimNames.Sub,
                        user.Id.ToString()),

                    new(JwtRegisteredClaimNames.Email,
                        user.Email),

                    new(JwtRegisteredClaimNames.Jti,
                        Guid.NewGuid().ToString()),

                    // ASP.NET Claims
                    new(ClaimTypes.NameIdentifier,
                        user.Id.ToString()),

                    new(ClaimTypes.Email,
                        user.Email),

                    new(ClaimTypes.Role,
                        user.Role.ToString()),

                    // Custom Claims
                    new("first_name",
                        user.FirstName),

                    new("last_name",
                        user.LastName)
                };

                var securityKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            _configuration["Jwt:Key"]!));

                var credentials =
                    new SigningCredentials(
                        securityKey,
                        SecurityAlgorithms.HmacSha256);

                var tokenDescriptor =
                    new JwtSecurityToken(
                        issuer: _configuration["Jwt:Issuer"],
                        audience: _configuration["Jwt:Audience"],
                        claims: claims,
                        expires: expiresAt,
                        signingCredentials: credentials);

                var accessToken =
                    new JwtSecurityTokenHandler()
                        .WriteToken(tokenDescriptor);
                return new LoginResponseDto
                {
                    AccessToken = accessToken,
                    ExpiresAt = expiresAt,
                    UserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Role = user.Role.ToString()
                };
            }
            else
            {
                throw new Exception("Invalid username or password");
            }

        }
    }
}
