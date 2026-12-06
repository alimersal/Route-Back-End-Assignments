using GymG01.Entities;
using System.Linq.Expressions;

namespace GymG01.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression , CancellationToken ct = default);
    }
}
