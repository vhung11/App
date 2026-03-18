using App.Data.Entities;
using App.Infrastructure.Context;
using App.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Implementations
{
    public class InterestTypeRepository : BaseRepositpry<InterestType>, IInterestTypeRepository
    {
        public InterestTypeRepository(ApplicationDbContext context) : base(context)
        {
        }

        protected override DbSet<InterestType> DbSet => context.InterestTypes;

        public InterestType? GetByRate(decimal rate) => DbSet.FirstOrDefault(i => i.Rate == rate);
    }
}