
using System.Reflection;

namespace mvc_starter.Models;

public sealed class Course
{
    public required int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Img { get; set; }
    public dynamic? ExtraProperties { get; set; }
}