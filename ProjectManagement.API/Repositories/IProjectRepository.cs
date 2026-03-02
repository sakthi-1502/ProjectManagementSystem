using ProjectManagement.API.Models;

namespace ProjectManagement.API.Repositories
{
    public interface IProjectRepository
    {
        Task<Project> AddAsync(Project project);
        Task<List<Project>> GetPagedAsync(int pageNumber, int pageSize);
        Task SoftDeleteAsync(int projectId);
    }
}
