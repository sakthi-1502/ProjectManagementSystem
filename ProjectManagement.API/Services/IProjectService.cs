using ProjectManagement.API.DTOs;

namespace ProjectManagement.API.Services
{
    public interface IProjectService
    {
        Task<ProjectResponseDto> CreateProjectAsync(CreateProjectDto dto);
        Task<List<ProjectResponseDto>> GetPagedProjectsAsync(int pageNumber, int pageSize);
        Task DeleteProjectAsync(int projectId);
    }
}
