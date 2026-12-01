using Microsoft.AspNetCore.Identity;

namespace Depi_S5_Authentication.Domain
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
