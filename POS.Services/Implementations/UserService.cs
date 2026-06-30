using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;
using POS.Repositories.Interfaces;
using POS.Services.Interfaces;

namespace POS.Services.Implementations;

public class UserService : GenericService<User, UserDto>, IUserService
{
    private readonly IUserRepository _userRepo;

    public UserService(IUserRepository repo) : base(repo)
    {
        _userRepo = repo;
    }

    public async Task<OperationResult<AccountDto>> Login(LoginDto loginRequest)
    {
        try
        {
            var result = await _userRepo.Login(loginRequest);
            if (result is null)
                return OperationResult<AccountDto>.Failure("No data found");

            var user = new AccountDto
            {
                UserId = result.Id,
                FirstName = result.FirstName,
                LastName = result.LastName,
                Username = result.Username,
                Roles = result.UserRoles!
                    .Select(ur => new RoleDto
                    {
                        Name = ur.Role!.Name,
                        Description = ur.Role.Description,
                        Permissions = ur.Role.RolePermissions!
                            .Select(rp => new PermissionDto
                            {
                                Name = rp.Permission!.Name,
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
