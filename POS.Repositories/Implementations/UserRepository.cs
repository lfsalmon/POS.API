using AutoMapper;
using Microsoft.EntityFrameworkCore;
using POS.Data.Context;
using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Repositories.Implementations;

public class UserRepository : GenericRepository<User, UserDto>, IUserRepository
{
    public UserRepository(POSContext db, IMapper mapper) : base(db, mapper)
    {
    }

    public async Task<User> Login(LoginDto loginRequest) => await _db.Users
                                                                .Include(r => r.UserRoles)
                                                                .ThenInclude(ur => ur.Role)
                                                                .ThenInclude(ur => ur.RolePermissions)
                                                                .ThenInclude(ur => ur.Permission)
                                                                .FirstOrDefaultAsync(u => u.Username == loginRequest.UserName 
                                                                                            && u.PasswordHash == loginRequest.Password);
    
    
}
