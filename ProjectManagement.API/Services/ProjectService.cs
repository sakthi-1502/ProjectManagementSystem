using ProjectManagement.API.Data;
using ProjectManagement.API.DTOs;
using ProjectManagement.API.Models;
using ProjectManagement.API.Repositories;

namespace ProjectManagement.API.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _repository;
        private readonly ApplicationDbContext _context;

        public ProjectService(IProjectRepository repository,
                              ApplicationDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<ProjectResponseDto> CreateProjectAsync(CreateProjectDto dto)
        {
            var manager = await _context.Users.FindAsync(dto.ManagerId);

            if (manager == null)
                throw new KeyNotFoundException("Manager not found");

            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                ManagerId = dto.ManagerId
            };

            var created = await _repository.AddAsync(project);

            return new ProjectResponseDto
            {
                ProjectId = created.ProjectId,
                Name = created.Name,
                Description = created.Description,
                ManagerName = manager.Name,
                CreatedDate = created.CreatedDate
            };
        }

        public async Task<List<ProjectResponseDto>> GetPagedProjectsAsync(int pageNumber, int pageSize)
        {
            var projects = await _repository.GetPagedAsync(pageNumber, pageSize);

            return projects.Select(p => new ProjectResponseDto
            {
                ProjectId = p.ProjectId,
                Name = p.Name,
                Description = p.Description,
                ManagerName = p.Manager.Name,
                CreatedDate = p.CreatedDate
            }).ToList();
        }

        public async Task DeleteProjectAsync(int projectId)
        {
            await _repository.SoftDeleteAsync(projectId);
        }
    }
}
