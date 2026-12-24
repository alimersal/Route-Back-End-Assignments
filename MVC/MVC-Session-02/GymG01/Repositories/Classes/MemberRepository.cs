using GymG01.Contexts;
using GymG01.Entities;
using GymG01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymG01.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext dbcontext;

        // Inject the DbContext From the Container
        public MemberRepository(GymDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }
        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbcontext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbcontext.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, ct);
        }
    }
}
