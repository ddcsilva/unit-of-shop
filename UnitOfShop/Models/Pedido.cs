namespace UnitOfShop.Models;

public sealed class Pedido
{
    public int Id { get; set; }
    public required string Numero { get; set; }
    public int ClienteId { get; set; }
    public required Cliente Cliente { get; set; }
}
