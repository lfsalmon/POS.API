using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;
using POS.Repositories.Implementations;
using POS.Repositories.Interfaces;
using POS.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Services.Implementations;

public class UserService : GenericService<User, UserDto>, IUserService
{
    public UserService(IUserRepository repo) : base(repo)
    {
    }

    public async  Task<OperationResult<AccountDto>> Login(LoginDto loginRequest)
    {
        try
        {
            var result = await (_repo as UserRepository).Login(loginRequest);
            if (result is null)
                return OperationResult<AccountDto>.Failure("No data found");

            var user=new AccountDto()
            {
                UserId=result.Id,
                FirstName = result.FirstName,
                LastName = result.LastName,
                Username=result.Username,
                Roles = result.UserRoles.
                            Select(ur => 
                                new RoleDto 
                                { 
                                    Name = ur.Role.Name,
                                    Description = ur.Role.Description,
                                    Permissions = ur.Role.RolePermissions.Select(rp => new PermissionDto
                                    {
                                        Name = rp.Permission.Name,
                                        Description = rp.Permission.Description,
                                        Code = rp.Permission.Code
                                    }).ToList(),
                                }).ToList()
            };
            return OperationResult<AccountDto>.Success(user);
        }
        catch (Exception ex)
        {
            return OperationResult<AccountDto>.Failure(ex.Message);
        }

    }
}
