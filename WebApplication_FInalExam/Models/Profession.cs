namespace WebApplication_FInalExam.Models
{
    public class Profession
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Team> Teams { get; set; } = [];

    }
}
