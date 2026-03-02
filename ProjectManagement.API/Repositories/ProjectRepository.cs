using Microsoft.EntityFrameworkCore;
using ProjectManagement.API.Data;
using ProjectManagement.API.Models;

namespace ProjectManagement.API.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ApplicationDbContext _context;

        public ProjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Project> AddAsync(Project project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project;
        }

        public async Task<List<Project>> GetPagedAsync(int pageNumber, int pageSize)
        {
            return await _context.Projects
                .Include(p => p.Manager)
                .Where(p => !p.IsDeleted)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task SoftDeleteAsync(int projectId)
        {
            var project = await _context.Projects.FindAsync(projectId);

            if (project == null)
                throw new KeyNotFoundException("Project not found");

            project.IsDeleted = true;

            await _context.SaveChangesAsync();
        }
    }
}
