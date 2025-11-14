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
            Image = "c_programming.jpg"
        };
        return View(course);
    }

    public IActionResult Details(int? id)
    {
        if (id == null)
        {
            return RedirectToAction("CourseList");
        }
        var course = Repository.GetCourseById(id);

        return View(course);
    }


    public IActionResult CourseList()
    {
        return View(Repository.Courses);
    }
}