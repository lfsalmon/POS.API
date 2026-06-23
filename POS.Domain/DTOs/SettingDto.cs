namespace POS.Domain.DTOs;

public class SettingDto: GenericDto
{
    public string? Key { get; set; }
    public string? Value { get; set; }
    public string? Description { get; set; }
}
