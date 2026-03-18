using App.Data.Entities;

namespace App.Infrastructure.Repositories
{
    public interface IAccountRepository : IBaseRepository<Account>
    {
        bool Exists(int id);
    }
}