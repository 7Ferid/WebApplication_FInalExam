using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication_FInalExam.Context;
using WebApplication_FInalExam.Helpers;
using WebApplication_FInalExam.Models;
using WebApplication_FInalExam.ViewModels.TeamViewModels;

namespace WebApplication_FInalExam.Areas.Admin.Controllers
{
    [Area("Admin")]
 /*   [Authorize(Roles = "Admin")]*/
    public class TeamController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderpath;
        public TeamController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderpath = Path.Combine(_environment.WebRootPath, "images");
        }

        public async Task<IActionResult> Index()
        {
            var team = await  _context.Teams.Select(x=> new TeamGetVM()
            {
                Id=x.Id,
                ImagePath=x.ImagePath,
                Name=x.Name,
                Description=x.Description,
                ProfessionName=x.Profession.Name
            }).ToListAsync();
            return View(team);
        }
        public async Task<IActionResult> Create()
        {
            await _sendProfessionsViewBag();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(TeamCreateVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var isExistProfession = await _context.Professions.AnyAsync(x => x.Id == vm.ProfessionId);
            if (!isExistProfession)
            {
                ModelState.AddModelError("ProfessionId", "bele Profession movcud deyil");
                return View(vm);
            }
            if (!vm.Image.CheckSize(2))
            {
                ModelState.AddModelError("Image", "sekil 2 mb dan cox ola bilmez!");
                return View(vm);
            }
            if (!vm.Image.CheckType("image"))
            {
                ModelState.AddModelError("Image", "yalniz sekil yuklene biler");
                return View(vm);
            }

            var uniqueFileName = await vm.Image.FileUpload(_folderpath);

            Team team = new()
            {
                Name = vm.Name,
                Description = vm.Description,
                ProfessionId = vm.ProfessionId,
                ImagePath = uniqueFileName
            };

            await _context.Teams.AddAsync(team);
            await _context.SaveChangesAsync();

           return RedirectToAction("Index");



        }

        public async Task<IActionResult> Delete(int id)
        {
            var findId = await _context.Teams.FindAsync(id);
            if (findId is null)
                return NotFound();

            _context.Teams.Remove(findId);
            await _context.SaveChangesAsync();

            var deleteImagePath = Path.Combine(_folderpath, findId.ImagePath);
            FileHelper.FileDelete(deleteImagePath);

            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Update(int id)
        {
            await _sendProfessionsViewBag();

            var team = await _context.Teams.FindAsync(id);
            if (team is null)
                return NotFound();

            TeamUpdateVM vm = new()
            {
                Name=team.Name,
                Description=team.Description,
                ProfessionId=team.ProfessionId

            };

            return View(vm);

        }
        [HttpPost]
        public async Task<IActionResult> Update(TeamUpdateVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);
            var existTeam = await _context.Teams.FindAsync(vm.Id);
            if (existTeam is null)
                return BadRequest();

          
            if (!vm.Image?.CheckSize(2)??false)
            {
                ModelState.AddModelError("Image", "sekil 2 mb dan cox ola bilmez!");
                return View(vm);
            }
            if (!vm.Image?.CheckType("image") ?? false)
            {
                ModelState.AddModelError("Image", "yalniz sekil yuklene biler");
                return View(vm);
            }
            //
            var isExistProfession = await _context.Professions.AnyAsync(x => x.Id == vm.ProfessionId);
            if (!isExistProfession)
            {
                ModelState.AddModelError("ProfessionId", "bele Profession movcud deyil");
                return View(vm);
            }
            //


            existTeam.Name = vm.Name;
            existTeam.Description = vm.Description;
            existTeam.ProfessionId = vm.ProfessionId;

            if(vm.Image is { })
            
            { 
                var deleteImagePath = Path.Combine(_folderpath, existTeam.ImagePath);
                FileHelper.FileDelete(deleteImagePath);
                var newImagePath = await vm.Image.FileUpload(_folderpath);

                existTeam.ImagePath = newImagePath;

            }
            _context.Teams.Update(existTeam);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        

        private async Task _sendProfessionsViewBag()
        {
            var professions = await _context.Professions.Select(x=> new SelectListItem()
            {
                Value=x.Id.ToString(),
                Text=x.Name
            }).ToListAsync();

            ViewBag.Professions = professions;
        }
    }
}
