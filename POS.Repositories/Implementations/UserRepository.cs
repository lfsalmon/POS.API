using AutoMapper;
using Microsoft.EntityFrameworkCore;
using POS.Data.Context;
using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Repositories.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace POS.Repositories.Implementations;

public class UserRepository : GenericRepository<User, UserDto>, IUserRepository
{
    public UserRepository(POSContext db, IMapper mapper) : base(db, mapper)
    {
    }

    public async Task<User?> Login(LoginDto loginRequest)
    {
        var passwordHash = HashPassword(loginRequest.Password);
        return await _db.Users
            .Include(r => r.UserRoles)
            .ThenInclude(ur => ur.Role)
            .ThenInclude(ur => ur.RolePermissions)
            .ThenInclude(ur => ur.Permission)
            .FirstOrDefaultAsync(u => u.Username == loginRequest.UserName
                                      && u.PasswordHash == passwordHash);
    }

    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}
