namespace UnitOfShop.Models;

public sealed class NumeroPedidoDuplicadoException(Exception innerException)
    : Exception("Já existe um pedido com esse número.", innerException);
