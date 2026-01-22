using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication_FInalExam.Context;
using WebApplication_FInalExam.Helpers;
using WebApplication_FInalExam.Models;
using WebApplication_FInalExam.ViewModels.ProfessionViewModels;
using WebApplication_FInalExam.ViewModels.TeamViewModels;

namespace WebApplication_FInalExam.Areas.Admin.Controllers
{
    [Area("Admin")]
  /*  [Authorize(Roles = "Admin")]*/
    public class ProfessionController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderpath;

        public ProfessionController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderpath = Path.Combine(_environment.WebRootPath, "images");
        }

        public async Task<IActionResult> Index()
        {
            var team = await _context.Professions.Select(x => new ProfessionGetVM()
            {
                Id = x.Id,
            
                Name = x.Name,
              
            }).ToListAsync();
            return View(team);
        }
        public async Task<IActionResult> Create()
        {
      
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(ProfessionCreateVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

           

            

            Profession team = new()
            {
                Name = vm.Name,
               
            };

            await _context.Professions.AddAsync(team);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");



        }

        public async Task<IActionResult> Delete(int id)
        {
            var findId = await _context.Professions.FindAsync(id);
            if (findId is null)
                return NotFound();

            _context.Professions.Remove(findId);
            await _context.SaveChangesAsync();


            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Update(int id)
        {


            var team = await _context.Professions.FindAsync(id);
            if (team is null)
                return NotFound();

            ProfessionUpdateVM vm = new()
            {
                Name = team.Name,
                

            };

            return View(vm);

        }
        [HttpPost]
        public async Task<IActionResult> Update(ProfessionUpdateVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);
            var existTeam = await _context.Professions.FindAsync(vm.Id);
            if (existTeam is null)
                return BadRequest();


            
            
            //
          
            //


            existTeam.Name = vm.Name;
           
            _context.Professions.Update(existTeam);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

    }
}
