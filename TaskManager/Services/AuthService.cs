using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.DTOs;
using TaskManager.Models;

namespace TaskManager.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _dbcontext;
        private readonly JwtService _jwt;

        public AuthService(AppDbContext dbcontext, JwtService jwt)
        {
            _dbcontext = dbcontext;
            _jwt = jwt;
        }

        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            if (await _dbcontext.Users.AnyAsync(u => u.Username.ToLower() == dto.Username.ToLower()))
            {
                return false;
            }
            var user = new User
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };
            _dbcontext.Users.Add(user);
            await _dbcontext.SaveChangesAsync();

            return true;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _dbcontext.Users.FirstOrDefaultAsync(u => u.Username.ToLower() == dto.Username.ToLower());

            if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                return null;
            }
            return new AuthResponseDto
            {
                Token = _jwt.GenerateJwtToken(user),
                Username = user.Username
            };
        }
    }
}
