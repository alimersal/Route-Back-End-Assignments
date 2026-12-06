using GymG01.Contexts;
using GymG01.Entities;
using GymG01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
 namespace GymG01.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    { // get Database Connection
        private readonly GymDbContext dbcontext;

        public PlanRepository(GymDbContext dbcontext)
        {
             this.dbcontext = dbcontext;
        }


        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbcontext.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbcontext.Plans.FindAsync([id] , cancellationToken:ct);
        }
    }
}
