namespace WorkProjectManager.Models
{
    public class ProjectEmployee
    {
        public int projectId { get; set; }
        public Project project { get; set; } = null!;

        public int employeeId { get; set; }
        public Employee employee { get; set; } = null!;
    }
}
