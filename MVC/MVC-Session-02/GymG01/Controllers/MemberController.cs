using GymG01.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymG01.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        // Inject the MemberService From the DI Container
        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }
        #region Get All Members

        //BaseUrl/Member/Index -> Get All members
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMembersAsync(ct);
            return View(result);
        }
        #endregion
        
        #region Get Member Details
        
        //BaseUrl/Member/Details/1 -> Get member details by id
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await memberService.GetMemberDetailsAsync(id, ct);
            
            if (result is null)
                return NotFound(); // Return 404 if member not found
                
            return View(result);
        }
        #endregion 
    }
}
