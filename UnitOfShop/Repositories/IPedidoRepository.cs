using UnitOfShop.Models;

namespace UnitOfShop.Repositories;

public interface IPedidoRepository
{
    void Adicionar(Pedido pedido);
    Task<Pedido?> ObterAsync(int id, CancellationToken cancellationToken);
}
