using UnitOfShop.Models;

namespace UnitOfShop.Repositories;

public interface IClienteRepository
{
    void Adicionar(Cliente cliente);
    Task<List<Cliente>> ListarAsync(CancellationToken cancellationToken);
}
