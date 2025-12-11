using TesteTecnico.Domain.Aggregates;

namespace TesteTecnico.Domain.Interfaces
{
    public interface IRepository
    {
        IUnitOfWork UnitOfWork { get; }
    }
}