using GymG01.Contexts;
using GymG01.Entities;
using GymG01.Repositories.Classes;
using GymG01.Repositories.Interfaces;
using GymG01.Services.Interfaces;
using GymG01.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
namespace GymG01.Controllers;

public class PlanController : Controller
{

    private readonly IPlanService planService;

    public PlanController(IPlanService planService)
    {
        this.planService = planService; // DI Conrianer
    }

    #region Get All Plans


    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var planVM = await planService.GetAllPlanAsync(ct);
        return View(planVM); // views(modal)
    }
    #endregion

    #region Edit Actions

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
    {
        var PLanVM = await planService.GetPlanToUpdateAsync(id, ct);
        if (PLanVM == null)
        {
            TempData["ErrorMessage"] = "This Plan cannot be edited.";
            return RedirectToAction(nameof(Index));
        }
        return View(PLanVM);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(plan);
        var result = await planService.UpdatePlanAsync(id, plan, ct);
        if(result)
        {
            TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
            return View(plan);
        }
    }
    #endregion

    #region MyRegion Active & Deactive Plan
    [HttpPost]
    public  IActionResult ToggleStatus(int id , CancellationToken ct = default)
    {
        var result = planService.ToggleActivationAsync(id, ct).Result;
        if (result)
        {
            TempData["SuccessMessage"] = "Plan status updated successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to update the plan status. Please try again.";
        }
        return RedirectToAction(nameof(Index));
    }
    #endregion

}




