using basics.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;

namespace basics.Controllers;

public class CourseController : Controller
{

    public IActionResult Index()
    {
        var course = new Course
        {
            Id = 1,
            Name = "ASP.NET Core MVC",
            Description = "Learn the basics of ASP.NET Core MVC.",
            Image = "c programming.jpg"
        };
        return View(course);
    }

    public IActionResult Details()
    {
        var course = new Course
        {
            Id = 1,
            Name = "ASP.NET Core MVC",
            Description = "Learn the basics of ASP.NET Core MVC.",
            Image = "c programming.jpg"
        };
        return View(course);
    }

    public IActionResult About()
    {
        return View("CourseIndex");
    }


    public IActionResult CourseList()
    {
        var courses = new List<Course>
        {
            new() { Id = 1, Name = "ASP.NET Core MVC", Description = "Learn the basics of ASP.NET Core MVC.", Image = "best courses.jpg" },
            new() { Id = 2, Name = "Entity Framework Core", Description = "Introduction to Entity Framework Core.", Image = "c programming.jpg" },
            new() { Id = 3, Name = "Razor Pages", Description = "Building web apps with Razor Pages.", Image = "udemy courses.jpg" }
        };
        return View(courses);
    }
}