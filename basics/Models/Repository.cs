namespace basics.Models;

public class Repository
{
    private static readonly List<Course> _courses = new();
    static Repository()
    {
        _courses = new List<Course>()
        {
            new() {
                Id = 1,
                Name = "ASP.NET Core MVC",
                Description = "Learn the basics of ASP.NET Core MVC.",
                Image = "best_courses.jpg",
                Tags = ["ASP.NET", "MVC", "C#"],
                IsActive = true,
                IsHome = true},
            new() {
                Id = 2, 
                Name = "Entity Framework Core", 
                Description = "Introduction to Entity Framework Core.", 
                Image = "c_programming.jpg",
                Tags = ["Entity Framework", "Database", "C#"],
                IsActive = true,
                IsHome = false},
            new() {
                Id = 3, 
                Name = "Razor Pages", 
                Description = "Building web apps with Razor Pages.", 
                Image = "udemy_courses.jpg",
                Tags = ["Razor", "Pages", "C#"],
                IsActive = true,
                IsHome = false}
        };
    }
    public static List<Course> Courses
    {
        get { return _courses; }
    }

    public static Course? GetCourseById(int? id)
    {
        return _courses.FirstOrDefault(c => c.Id == id);
    }
}