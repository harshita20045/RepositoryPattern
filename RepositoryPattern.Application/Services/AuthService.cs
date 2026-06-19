using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryPattern.Application.Common;
using RepositoryPattern.Application.Interfaces.Repositories;
using RepositoryPattern.Application.Interfaces.Services;
using RepositoryPattern.Domain.Entities;

namespace RepositoryPattern.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repo;
        private readonly IJwtService _jwt;

        public AuthService(IUserRepository repo, IJwtService jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public async Task<string> Register(string username, string password)
        {
            var user = new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
            };

            await _repo.AddAsync(user);
            return _jwt.GenerateToken(user);
        }

        public async Task<string> Login(string username, string password)
        {
            var user = await _repo.GetByUsernameAsync(username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new Exception("Invalid credentials");

            return _jwt.GenerateToken(user);
        }
    }
}
