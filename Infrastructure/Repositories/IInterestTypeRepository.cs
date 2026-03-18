using App.Data.Entities;

namespace App.Infrastructure.Repositories
{
    public interface IInterestTypeRepository : IBaseRepository<InterestType>
    {
        InterestType? GetByRate(decimal rate);
    }
}