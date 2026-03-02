using ProjectManagement.API.Models;

namespace ProjectManagement.API.Services
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}
