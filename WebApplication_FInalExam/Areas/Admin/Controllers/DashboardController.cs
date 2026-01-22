using Microsoft.AspNetCore.Mvc;

namespace WebApplication_FInalExam.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }

}
