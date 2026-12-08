using Microsoft.AspNetCore.Mvc;
using System.Numerics;
using WebApplication2.Dbcontext;
using WebApplication2.ModelViews;
using WebApplication2.ModelViews.plane;
using WebApplication2.reposetaries.interfaces;
using WebApplication2.Service.Intefaces;
using Plane = WebApplication2.Entites.Plane;

namespace WebApplication2.Controllers
{
    public class PlaneController: Controller
    {
      
        private IplaneSevice _planesevice;
        public PlaneController(IplaneSevice planeservice)
        {
            _planesevice = planeservice;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {

            var  planviewmodel= await _planesevice.GetPlanesAsync(ct);
            return View( planviewmodel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {



            var plan =await _planesevice.EditForm(id, ct);
            if (plan == null)
            {
                TempData["Erorr Message"] = "plan cant be Edited";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);

        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdatplanViewModel plane, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(plane);

            
            if(! await _planesevice.EditForm(id, plane, ct))
            {
                TempData["ErorrMessage"] = "plan cant be Edited";
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");

        }

     public async  Task<IActionResult>  activateandDeactivate(int id,CancellationToken ct)
        {
            if(await _planesevice.activaeandDeactivate(id,ct))
            {

                return RedirectToAction(nameof(Index));
            }
            TempData["Erorr Message"] = "plan cant be Activated or deactivate";

            return RedirectToAction(nameof(Index));
        }
    }
}
