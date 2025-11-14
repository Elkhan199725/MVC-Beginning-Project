
namespace basics.Models;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string[]? Tags { get; set; }
    public bool IsActive { get; set; }
    public bool  IsHome { get; set; }
}