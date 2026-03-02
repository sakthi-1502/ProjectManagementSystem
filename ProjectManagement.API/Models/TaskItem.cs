namespace ProjectManagement.API.Models
{
    public class TaskItem
    {
        public int TaskItemId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }  // Open, InProgress, Completed

        public string Priority { get; set; } // High, Medium, Low

        public DateTime DueDate { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; }

        public int AssignedToUserId { get; set; }
        public User AssignedToUser { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;
    }
}
