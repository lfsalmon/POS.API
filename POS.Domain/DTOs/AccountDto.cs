using POS.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Domain.DTOs;

public  class AccountDto
{
    public Guid UserId { get; set; }
    public string? Username { get; set; }
    public string FirstName { get; set; }
    public string? LastName { get; set; }
    public List<RoleDto> Roles { get; set; }
}
