using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UnitOfShop.Contracts;
using UnitOfShop.Data;
using Xunit;

namespace UnitOfShop.Tests;

public sealed class PedidosTests : IDisposable
{
    private readonly string _banco = Path.Combine(Path.GetTempPath(), $"unitofshop-{Guid.NewGuid():N}.db");
    private readonly WebApplicationFactory<Program> _app;
    private readonly HttpClient _http;

    public PedidosTests()
    {
        _app = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:UnitOfShop", $"Data Source={_banco};Pooling=False"));
        _http = _app.CreateClient();
    }

    public void Dispose()
    {
        _http.Dispose();
        _app.Dispose();
        File.Delete(_banco);
    }

    [Fact]
    public async Task Criar_retorna_endereco_do_pedido_com_seu_cliente()
    {
        var resposta = await CriarAsync(" PED-001 ", " Ana Lima ");
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);

        var pedido = await resposta.Content.ReadFromJsonAsync<PedidoResponse>();
        Assert.NotNull(pedido);
        Assert.Equal("PED-001", pedido.Numero);
        Assert.Equal("Ana Lima", pedido.Cliente.Nome);
        Assert.True(pedido.Cliente.Id > 0);
        Assert.Equal($"/v1/pedidos/{pedido.Id}", resposta.Headers.Location?.AbsolutePath);
        Assert.Equal(pedido, await _http.GetFromJsonAsync<PedidoResponse>(resposta.Headers.Location));
    }

    [Fact]
    public async Task Numero_repetido_reverte_a_inclusao_do_segundo_cliente()
    {
        var primeiro = await CriarAsync("PED-001", "Ana Lima");
        Assert.Equal(HttpStatusCode.Created, primeiro.StatusCode);

        var segundo = await CriarAsync(" PED-001 ", "Bruno Reis");
        Assert.Equal(HttpStatusCode.Conflict, segundo.StatusCode);
        Assert.Equal("application/problem+json", segundo.Content.Headers.ContentType?.MediaType);

        var clientes = await _http.GetFromJsonAsync<ClienteResponse[]>("/v1/clientes");
        Assert.Equal("Ana Lima", Assert.Single(clientes!).Nome);

        // Outra instância do contexto lê apenas o que foi confirmado no SQLite.
        await using var scope = _app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DataContext>();
        var pedido = await db.Pedidos.Include(p => p.Cliente).SingleAsync();
        Assert.Equal("PED-001", pedido.Numero);
        Assert.Equal("Ana Lima", pedido.Cliente.Nome);
    }

    [Theory]
    [InlineData(" ", "Ana", "Numero")]
    [InlineData("PED-001", "  ", "NomeCliente")]
    public async Task Campo_em_branco_retorna_erro_sem_gravar_cliente(string numero, string nome, string campo)
    {
        var resposta = await CriarAsync(numero, nome);
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var erro = await resposta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains(campo, erro!.Errors.Keys);
        Assert.Empty((await _http.GetFromJsonAsync<ClienteResponse[]>("/v1/clientes"))!);
    }

    [Fact]
    public async Task Consultar_pedido_inexistente_retorna_404()
    {
        var resposta = await _http.GetAsync("/v1/pedidos/999");
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);
    }

    private Task<HttpResponseMessage> CriarAsync(string numero, string nomeCliente) =>
        _http.PostAsJsonAsync("/v1/pedidos", new { numero, nomeCliente });
}
