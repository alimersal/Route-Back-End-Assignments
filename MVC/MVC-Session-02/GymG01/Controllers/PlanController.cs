  using GymG01.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GymG01.Controllers
{
    public class PlanController : Controller
    {
        //Database Conncection
        private GymDbContext context = new GymDbContext();

        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index()
        {
            var plans = await context.Plans.ToListAsync();
            return View(plans);
        }
    }
}
