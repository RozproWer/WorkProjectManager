using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkProjectManager.Models
{
    public class ProjectTask
    {
        public enum TaskStatus
        {
            ToDo = 0,
            InProgress = 1,
            Done = 2
        }

        [Key]
        public int taskId { get; set; }

        [Required, MaxLength(200)]
        public string name { get; set; } = null!;

        [Required, MaxLength(1000)]
        public string description { get; set; } = null!;

        [Required]
        public TaskStatus status { get; set; } = TaskStatus.ToDo;

        [Required]
        public int projectId { get; set; }

        [ForeignKey(nameof(projectId))]
        public Project? project { get; set; }

        public int? employeeId { get; set; }

        [ForeignKey(nameof(employeeId))]
        public Employee? employee { get; set; }
    }
}
