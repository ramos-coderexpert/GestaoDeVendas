namespace GestaoDeVendas.Domain.IRepositories
{
    public interface IUnitOfWork : IDisposable
    {
        IClienteRepository Clientes { get; }
        IProdutoRepository Produtos { get; }
        IVendaRepository Vendas { get; }

        void Commit();
    }
}