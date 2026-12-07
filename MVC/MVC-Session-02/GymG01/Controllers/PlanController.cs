using GymG01.Contexts;
using GymG01.Entities;
using GymG01.Repositories.Classes;
using GymG01.Repositories.Interfaces;
using GymG01.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GymG01.Controllers;

    public class PlanController : Controller
    {
    private readonly IPlanRepository planRepo;
    private readonly IMembershipRepository membershipRepo;

    public PlanController(IPlanRepository planRepo, IMembershipRepository membershipRepo)
    {
        this.planRepo = planRepo;
        this.membershipRepo = membershipRepo;
    }
    public async Task<IActionResult> Index()
    {
       var plans = await planRepo.GetAllAsync();
        var planVM = plans.Select(P => new PlanViewModel()
        {
            Id = P.Id,
            Name = P.Name,
            Description = P.Description,
            DurationDays = P.DurationDays,
            Price = P.Price,
            IsActive = P.IsActive
        });
       return View(planVM); // views(modal)
    }
    
    #region Edit Actions
    public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
    {
        var plan = await planRepo.GetByIdAsync(id, ct);
        if (plan == null || !plan.IsActive)
        {
            //error Message -> Future Implementation
            return RedirectToAction(nameof(Index));
        }
        // you cannot update a plan already has active memberships
        // has memberships or not ?
        var hasMemberships = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
        if(hasMemberships)
        {
          //error Message -> Future Implementation
          return RedirectToAction(nameof(Index));
        }

        EditPlanViewModel PlanVm = new EditPlanViewModel()
        {
            Name = plan.Name,
            Price = plan.Price,
            Description = plan.Description,
            DurationDays = plan.DurationDays
        };


        return View(PlanVm);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id ,EditPlanViewModel plan , CancellationToken ct) 
    {
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError(string.Empty, "Failed to Update Plan, try again later...");
            return View(plan);
        }

        // Get plan from database
        var planDB = await planRepo.GetByIdAsync(id, ct);
        if (planDB == null || !planDB.IsActive)
        {
            //error Message -> Future Implementation
            return RedirectToAction(nameof(Index));
        }

        var hasMemberships = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
        if (hasMemberships)
        {
            //error Message -> Future Implementation
            return RedirectToAction(nameof(Index));
        }

        // Ready to update 
        // Manual Mapping
        // update local [application]
        planDB.Price = plan.Price;
        planDB.Description = plan.Description;
        planDB.DurationDays = plan.DurationDays;
        planDB.UpdatedAt = DateTime.Now;
        // updatevon database -> SaveChanges() -> Dbcontext -> Repo
       var result = await planRepo.UpdateAsync(ct);
        if (result > 0)
        {
            //success Message -> Future Implementation
            return RedirectToAction(nameof(Index));
        }
        // ModelError
        ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
        return View(plan);

    }
    


    #endregion
}



