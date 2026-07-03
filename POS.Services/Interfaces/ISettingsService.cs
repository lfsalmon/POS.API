using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace POS.Services.Interfaces;

public interface ISettingsService : IGenericService<Setting, SettingDto>
{
    public Task<OperationResult<List<SettingDto>>> GetAllsettingsAsync();
    public Task<OperationResult<List<PublicSettingDto>>> GetPublicSettingsAsync();
}
