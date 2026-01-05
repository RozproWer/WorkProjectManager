using System.ComponentModel.DataAnnotations;

namespace WorkProjectManager.Models
{
    public class Employee
    {
        [Key]
        public int employeeId { get; set; }

        [Required, MaxLength(100)]
        public string firstName { get; set; } = null!;

        [Required, MaxLength(100)]
        public string lastName { get; set; } = null!;

        [Required, MaxLength(150)]
        public string email { get; set; } = null!;


        public string tel { get; set; }

        //[Required]
        //public string passwordHash { get; set; } = null!;

        [Required, MaxLength(50)]
        public string role { get; set; } = "Employee";

        public ICollection<ProjectEmployee>? ProjectEmployees { get; set; }
        public ICollection<ProjectTask>? Tasks { get; set; } 
    }
}
