using App.Data.Entities;
using App.Infrastructure.Context;
using App.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Implementations
{
    public class AccountRepository : BaseRepositpry<Account>, IAccountRepository
    {
        public AccountRepository(ApplicationDbContext context) : base(context)
        {
        }

        protected override DbSet<Account> DbSet => context.Accounts;

        public bool Exists(int id)
        {
            return DbSet.Any(a => a.Id == id);
        }
    }
}