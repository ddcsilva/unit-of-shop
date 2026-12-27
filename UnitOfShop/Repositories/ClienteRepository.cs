using Microsoft.EntityFrameworkCore;
using UnitOfShop.Data;
using UnitOfShop.Models;

namespace UnitOfShop.Repositories;

public sealed class ClienteRepository(DataContext context) : IClienteRepository
{
    public void Adicionar(Cliente cliente) => context.Clientes.Add(cliente);

    public Task<List<Cliente>> ListarAsync(CancellationToken cancellationToken) =>
        context.Clientes.AsNoTracking().OrderBy(c => c.Id).ToListAsync(cancellationToken);
}
