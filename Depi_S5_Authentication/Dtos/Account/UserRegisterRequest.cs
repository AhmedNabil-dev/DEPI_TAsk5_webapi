namespace Depi_S5_Authentication.Dtos.Account
{
    public record UserRegisterRequest(string Email, string Password, string? FullName = null);
}
