using Depi_S5_Authentication.Domain;

namespace Depi_S5_Authentication.Services
{
    public interface IJwtService
    {
        string GenerateToken(ApplicationUser user, IEnumerable<string>? roles = null);
    }
}
