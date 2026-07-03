using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;
using POS.Repositories.Interfaces;
using POS.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Services.Implementations
{
    public class SettingsService : GenericService<Setting, SettingDto>, ISettingsService
    {

        public SettingsService(ISettingsRepository repo) : base(repo)
        {
        }

        public async Task<OperationResult<List<SettingDto>>> GetAllsettingsAsync()
        {
            var result = await (_repo as ISettingsRepository).GetSetttings();
            if (result == null)
            {
                return OperationResult<List<SettingDto>>.Failure("Failed to retrieve settings.");
            }
            return OperationResult<List<SettingDto>>.Success(result);
        }

        public async Task<OperationResult<List<PublicSettingDto>>> GetPublicSettingsAsync()
        {
            var result = await (_repo as ISettingsRepository).GetSetttings();
            var publicSettings = (result ?? []).Select(s => new PublicSettingDto
            {
                Key = s.Key ?? string.Empty,
                Value = s.Value ?? string.Empty
            }).ToList();
            return OperationResult<List<PublicSettingDto>>.Success(publicSettings);
        }
    }
}
