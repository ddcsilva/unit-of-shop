namespace UnitOfShop.Data;

public interface IUnitOfWork
{
    Task CommitAsync(CancellationToken cancellationToken);
}
