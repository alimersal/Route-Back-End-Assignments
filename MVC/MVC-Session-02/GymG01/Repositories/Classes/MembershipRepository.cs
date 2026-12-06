using GymG01.Contexts;
using GymG01.Entities;
using GymG01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymG01.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Memberships.AnyAsync(expression, ct);
        }
    }
}
