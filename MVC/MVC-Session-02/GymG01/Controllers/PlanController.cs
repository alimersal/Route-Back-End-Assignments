using GymG01.Contexts;
using GymG01.Repositories.Classes;
using GymG01.Repositories.Interfaces;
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
        return View(plans); // views(modal)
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
        return View(plan);
    }
    #endregion
}

