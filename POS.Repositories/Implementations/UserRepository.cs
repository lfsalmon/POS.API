using AutoMapper;
using Microsoft.EntityFrameworkCore;
using POS.Data.Context;
using POS.Domain.DTOs;
using POS.Domain.Helpers;
using POS.Domain.Models;
using POS.Repositories.Interfaces;

namespace POS.Repositories.Implementations;

public class UserRepository : GenericRepository<User, UserDto>, IUserRepository
{
    public UserRepository(POSContext db, IMapper mapper) : base(db, mapper)
    {
    }

    public async Task<User?> Login(LoginDto loginRequest)
    {
        var user = await _db.Users
            .Include(r => r.UserRoles)
            .ThenInclude(ur => ur.Role)
            .ThenInclude(ur => ur.RolePermissions)
            .ThenInclude(ur => ur.Permission)
            .FirstOrDefaultAsync(u => u.Username == loginRequest.UserName);

        if (user is null) return null;

        return PasswordHelper.Verify(loginRequest.Password, user.PasswordHash!)
            ? user
            : null;
    }
}
