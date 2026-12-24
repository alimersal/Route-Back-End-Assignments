using GymG01.Repositories.Interfaces;
using GymG01.Services.Interfaces;
using GymG01.ViewModels.Plan;
namespace GymG01.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanService(IPlanRepository planRepo , IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync();
            // Cast From Plan to PlanViewModel
            var planVM = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });
            return planVM;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {

            // Get plan from database
            var planDB = await planRepo.GetByIdAsync(id, ct);
            if (planDB == null || !planDB.IsActive) return null;


            var hasMemberships = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hasMemberships) return null;

            EditPlanViewModel PlanVm = new EditPlanViewModel()
            {
                Name = planDB.Name,
                Price = planDB.Price,
                Description = planDB.Description,
                DurationDays = planDB.DurationDays
            };

            return PlanVm;
        }

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planDB = await planRepo.GetByIdAsync(id, ct);

            if (planDB == null || !planDB.IsActive) return false;  
            var hasMemberships = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hasMemberships) return false;

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateOnly.FromDateTime(DateTime.Now);
            var result = await planRepo.UpdateAsync(ct);
            if (result > 0) return true;
            return false;
        }
        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            // Get plan from database
            var plan = await planRepo.GetPlanByIdAsync(id, ct);
            if (plan == null) return false;

            var hasMemberships = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hasMemberships) return false;

            // soft delete 
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateOnly.FromDateTime(DateTime.Now);

            //Save changes to the database
            return await planRepo.UpdateAsync(ct) > 0;

        }
    }
}
