using App.Data.Entities;
using App.Infrastructure.Context;
using App.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Implementations
{
    public class AccountBalanceRepository : BaseRepositpry<AccountBalance>, IAccountBalanceRepository
    {
        public AccountBalanceRepository(ApplicationDbContext context) : base(context)
        {
        }
        
        protected override DbSet<AccountBalance> DbSet => context.AccountBalances;

        public IEnumerable<AccountBalance> GetByAccountId(int id) => DbSet.Where(ab => ab.AccountId == id).ToList();

        public AccountBalance? GetByAccountIdAndType(int id, string type) => DbSet.FirstOrDefault(ab => ab.AccountId == id && ab.Type == type);
    }
}