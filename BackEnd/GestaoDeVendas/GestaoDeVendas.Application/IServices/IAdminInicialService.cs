namespace GestaoDeVendas.Application.IServices
{
    public interface IAdminInicialService
    {
        bool CriarSeNaoExistir(string email, string senha);
    }
}
