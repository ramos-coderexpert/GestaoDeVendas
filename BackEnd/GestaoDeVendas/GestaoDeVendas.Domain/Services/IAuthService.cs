namespace GestaoDeVendas.Domain.Services
{
    public interface IAuthService
    {
        string GenerateJwtToken(Guid id, string email, string role);
        string ComputeSha256Hash(string password);
    }
}