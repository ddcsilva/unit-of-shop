using Microsoft.AspNetCore.Mvc;
using UnitOfShop.Contracts;
using UnitOfShop.Repositories;

namespace UnitOfShop.Controllers;

[ApiController]
[Route("v1/clientes")]
[Tags("Clientes")]
public sealed class ClienteController(IClienteRepository clientes) : ControllerBase
{
    [HttpGet]
    [Produces("application/json")]
    [EndpointSummary("Lista os clientes gravados, em ordem de cadastro.")]
    public async Task<IEnumerable<ClienteResponse>> Listar(CancellationToken cancellationToken)
    {
        var lista = await clientes.ListarAsync(cancellationToken);
        return lista.Select(c => new ClienteResponse(c.Id, c.Nome));
    }
}
