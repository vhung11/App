using App.Data.Entities;

namespace App.Infrastructure.Repositories
{
    public interface IAccountBalanceRepository : IBaseRepository<AccountBalance>
    {
        IEnumerable<AccountBalance> GetByAccountId(int id);
        AccountBalance? GetByAccountIdAndType(int id, string type);
    }
}