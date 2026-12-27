using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using UnitOfShop.Contracts;
using UnitOfShop.Data;
using UnitOfShop.Repositories;
using UnitOfShop.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("UnitOfShop")));
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<PedidoService>();
builder.Services.AddSwaggerGen(options =>
{
    options.SchemaFilter<ExemploPedido>();
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "UnitOfShop",
        Version = "v1",
        Description = "Crie um pedido e repita o número com outro nome. " +
            "Depois, consulte os clientes para verificar que a segunda inclusão foi desfeita."
    });
});

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DataContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DocumentTitle = "UnitOfShop | API de pedidos";
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "UnitOfShop v1");
    });
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.MapControllers();
app.Run();

public partial class Program;
