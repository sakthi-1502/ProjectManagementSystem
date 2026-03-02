namespace ProjectManagement.API.DTOs
{
    public class TaskResponseDto
    {
        public int TaskItemId { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public string ProjectName { get; set; }
        public string AssignedUserName { get; set; }
        public DateTime DueDate { get; set; }
    }
}
