using UnitOfShop.Models;

namespace UnitOfShop.Contracts;

public sealed record ClienteResponse(int Id, string Nome);

public sealed record PedidoResponse(int Id, string Numero, ClienteResponse Cliente)
{
    public static PedidoResponse De(Pedido pedido) =>
        new(pedido.Id, pedido.Numero, new ClienteResponse(pedido.ClienteId, pedido.Cliente.Nome));
}
