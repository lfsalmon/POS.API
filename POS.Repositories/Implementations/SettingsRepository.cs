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

public class SettingsRepository : GenericRepository<Setting, SettingDto>, ISettingsRepository
{
    public SettingsRepository(POSContext db, IMapper mapper) : base(db, mapper)
    {
    }

    public async Task<List<SettingDto>> GetSetttings()
    {
        return await _db.Settings.Select(s => _mapper.Map<SettingDto>(s)).ToListAsync();
    }
}
