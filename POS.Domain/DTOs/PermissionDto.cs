namespace POS.Domain.DTOs;

public class PermissionDto : GenericDto
{
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
}
