namespace POS.Domain.DTOs;

public class CategoryDto : GenericDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
