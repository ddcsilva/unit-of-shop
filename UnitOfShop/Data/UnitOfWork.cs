using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using UnitOfShop.Models;

namespace UnitOfShop.Data;

public sealed class UnitOfWork(DataContext context) : IUnitOfWork
{
    private const int SqliteConstraintUnique = 2067;

    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        try
        {
            // O EF Core abre uma transação para os dois INSERTs e a reverte em caso de falha.
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is SqliteException { SqliteExtendedErrorCode: SqliteConstraintUnique }
            && ex.Entries.Any(entry => entry.Entity is Pedido))
        {
            throw new NumeroPedidoDuplicadoException(ex);
        }
    }
}
