using UnitOfShop.Data;
using UnitOfShop.Models;
using UnitOfShop.Repositories;

namespace UnitOfShop.Services;

public sealed class PedidoService(
    IClienteRepository clientes,
    IPedidoRepository pedidos,
    IUnitOfWork unitOfWork)
{
    public async Task<Pedido> CriarAsync(string numero, string nomeCliente, CancellationToken cancellationToken)
    {
        var cliente = new Cliente { Nome = nomeCliente.Trim() };
        var pedido = new Pedido { Numero = numero.Trim(), Cliente = cliente };

        clientes.Adicionar(cliente);
        pedidos.Adicionar(pedido);
        await unitOfWork.CommitAsync(cancellationToken);

        return pedido;
    }
}
