using System.ComponentModel.DataAnnotations;

namespace WebApplication_FInalExam.ViewModels.TeamViewModels
{
    public class TeamCreateVM
    {
        [Required,MaxLength(256),MinLength(3)]
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IFormFile Image { get; set; } = null!;
        public int ProfessionId { get; set; } 
    }
}
