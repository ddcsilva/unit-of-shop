using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace UnitOfShop.Contracts;

public sealed class ExemploPedido : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type == typeof(CriarPedido) && schema is OpenApiSchema pedido)
        {
            pedido.Example = new JsonObject
            {
                ["numero"] = "PED-001",
                ["nomeCliente"] = "Ana Lima"
            };
        }
    }
}
