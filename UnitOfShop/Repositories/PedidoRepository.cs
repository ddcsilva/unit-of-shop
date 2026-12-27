using Microsoft.EntityFrameworkCore;
using UnitOfShop.Data;
using UnitOfShop.Models;

namespace UnitOfShop.Repositories;

public sealed class PedidoRepository(DataContext context) : IPedidoRepository
{
    public void Adicionar(Pedido pedido) => context.Pedidos.Add(pedido);

    public Task<Pedido?> ObterAsync(int id, CancellationToken cancellationToken) =>
        context.Pedidos.AsNoTracking().Include(p => p.Cliente)
            .SingleOrDefaultAsync(p => p.Id == id, cancellationToken);
}
