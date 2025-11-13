using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using mvc_starter.Models;

namespace mvc_starter.Controllers;

public class CourseController : Controller
{
    public IActionResult Index()
    {
        Course course = new Course
        {
            Id = 1,
            Title = "ASP.NET Core for Beginners",
            Description = "Learn the basics of ASP.NET Core and build your first web application.",
            Img = "aspnetcore.webp",
            ExtraProperties = new { Level = "Beginner", Duration = "4 weeks" }
        };
        return View(course);
    }

    public IActionResult Courses()
    {
        List<Course> courses = new List<Course>();
        courses.Add(new Course
        {
            Id = 1,
            Title = "ASP.NET Core for Beginners",
            Description = "Learn the basics of ASP.NET Core and build your first web application.",
            Img = "aspnetcore.webp",
            ExtraProperties = new { Level = "Beginner", Duration = "4 weeks" }
        });
        courses.Add(new Course
        {
            Id = 2,
            Title = "Advanced ASP.NET Core",
            Description = "Deep dive into advanced topics of ASP.NET Core development.",
            Img = "aspnetcore2.png",
            ExtraProperties = new { Level = "Advanced", Duration = "6 weeks" }
        });
        courses.Add(new Course
        {
            Id = 3,
            Title = "Entity Framework Core",
            Description = "Master data access with Entity Framework Core.",
            Img = "aspnetcore3.webp",
            ExtraProperties = new { Level = "Intermediate", Duration = "5 weeks" }
        });
        return View(courses);
    }

    public IActionResult Details(int id)
    {
        // For demonstration, returning a dummy course based on the provided id
        Course course = new Course
        {
            Id = id,
            Title = $"Course {id} Title",
            Description = $"Description for Course {id}.",
            Img = "defaultcourse.png",
            ExtraProperties = new { Level = "Unknown", Duration = "Unknown" }
        };
        return View(course);
    }
}