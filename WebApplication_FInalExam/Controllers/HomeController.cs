using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication_FInalExam.Context;
using WebApplication_FInalExam.ViewModels.TeamViewModels;


namespace WebApplication_FInalExam.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var team = await _context.Teams.Select(x => new TeamGetVM()
            {
                Id = x.Id,
                ImagePath = x.ImagePath,
                Name = x.Name,
                Description = x.Description,
                ProfessionName = x.Profession.Name
            }).ToListAsync();
            return View(team);
        }
    }
}
