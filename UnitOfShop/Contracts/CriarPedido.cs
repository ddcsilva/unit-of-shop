using System.ComponentModel.DataAnnotations;

namespace UnitOfShop.Contracts;

public sealed class CriarPedido
{
    [Required(ErrorMessage = "Informe o número do pedido.")]
    [MaxLength(40, ErrorMessage = "O número do pedido deve ter até 40 caracteres.")]
    public required string Numero { get; init; }

    [Required(ErrorMessage = "Informe o nome do cliente.")]
    [MaxLength(120, ErrorMessage = "O nome do cliente deve ter até 120 caracteres.")]
    public required string NomeCliente { get; init; }
}
