namespace ProjectManagement.API.DTOs
{
    public class ProjectResponseDto
    {
        public int ProjectId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ManagerName { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
