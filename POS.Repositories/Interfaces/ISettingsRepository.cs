using POS.Domain.DTOs;
using POS.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Repositories.Interfaces;

public interface ISettingsRepository : IGenericRepository<Setting, SettingDto>
{
    public Task<List<SettingDto>> GetSetttings();
}
