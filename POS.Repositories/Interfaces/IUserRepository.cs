using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Repositories.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Repositories.Interfaces
{
    public interface IUserRepository: IGenericRepository< User, UserDto>
    {
        public Task<User?> Login(LoginDto loginRequest);
    }
}
