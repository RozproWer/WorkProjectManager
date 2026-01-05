using System.ComponentModel.DataAnnotations;

namespace WorkProjectManager.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(300)]
        public string Name { get; set; } = null!;

        [Required, MaxLength(1000)]
        public string Description { get; set; } = null!;

        public ICollection<ProjectTask>? Tasks { get; set; } 
        public ICollection<ProjectEmployee>? ProjectEmployees { get; set; }
    }
}
