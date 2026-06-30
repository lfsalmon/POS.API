using POS.Domain.DTOs;
using POS.Domain.Results;

namespace POS.Services.Interfaces;

public interface IAuthService
{
    Task<OperationResult<string>> LoginAsync(LoginDto loginRequest);
}
