namespace POS.Domain.DTOs;

public class RoleDto : GenericDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public List<PermissionDto> Permissions { get; set; }
}
