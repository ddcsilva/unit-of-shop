using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using UnitOfShop.Contracts;
using UnitOfShop.Models;
using UnitOfShop.Repositories;
using UnitOfShop.Services;

namespace UnitOfShop.Controllers;

[ApiController]
[Route("v1/pedidos")]
[Tags("Pedidos")]
public sealed class PedidoController(PedidoService service, IPedidoRepository pedidos) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Cadastra um novo cliente e seu pedido em uma única transação.")]
    [Consumes("application/json")]
    [ProducesResponseType<PedidoResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<PedidoResponse>> Criar([Required] CriarPedido dados, CancellationToken cancellationToken)
    {
        try
        {
            var pedido = await service.CriarAsync(dados.Numero, dados.NomeCliente, cancellationToken);
            return CreatedAtAction(nameof(Obter), new { id = pedido.Id }, PedidoResponse.De(pedido));
        }
        catch (NumeroPedidoDuplicadoException ex)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: ex.Message);
        }
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Consulta um pedido pelo ID e inclui o cliente.")]
    [ProducesResponseType<PedidoResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<PedidoResponse>> Obter(int id, CancellationToken cancellationToken)
    {
        var pedido = await pedidos.ObterAsync(id, cancellationToken);
        return pedido is null ? NotFound() : Ok(PedidoResponse.De(pedido));
    }
}
