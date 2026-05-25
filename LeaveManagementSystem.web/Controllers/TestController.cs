using LeaveManagementSystem.web.Models;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystem.web.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            var data = new TestModelView
            {
                Name = "Student",
                DateOfBirth = new DateTime(2000, 01, 1)
            };
            return View(data);
        }
    }
}
