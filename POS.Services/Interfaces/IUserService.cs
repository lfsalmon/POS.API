using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Services.Interfaces;

public interface IUserService: IGenericService<User,UserDto>
{
    public Task<OperationResult<AccountDto>> Login(LoginDto loginRequest);
}
