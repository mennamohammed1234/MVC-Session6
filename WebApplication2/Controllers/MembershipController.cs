using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication2.ModelViews.MemberShip;
using WebApplication2.Service.Intefaces;

namespace WebApplication2.Controllers
{
    public class MembershipController : Controller
    {
        private IMembershipService _membershipservice;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipservice = membershipService;
        }

        public async Task<IActionResult>   Index(CancellationToken ct)                                                                       
        {
            var memberships = await _membershipservice.GetallMemberships(ct);
            return View(memberships);
        }
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await  _membershipservice.GetMemberList(ct),"Id","Name");
            ViewBag.Plans = new SelectList(await _membershipservice.GetplanList(ct), "Id", "Name");
            
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create( CreateMemberShipViewModel addedmember, CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await _membershipservice.GetMemberList(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _membershipservice.GetplanList(ct), "Id", "Name");
            if (!ModelState.IsValid) return View(addedmember);

         if(!await _membershipservice.AddMember(addedmember,ct)) return View(addedmember);

            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int memberid, CancellationToken ct)
        {
         
            if(await _membershipservice.Cancel(memberid,ct)) TempData["ErorrMessage"] = "membership acnt b canceld";

            return RedirectToAction("Index");
        }
    }
}
