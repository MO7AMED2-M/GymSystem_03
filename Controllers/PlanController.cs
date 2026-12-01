using GymSystem_01.Context;
using GymSystem_01.Entities;
using GymSystem_01.Repositories.Classes;
using GymSystem_01.Repositories.Interfaces;
using GymSystem_01.ViewModel.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_01.Controllers
{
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

           
            return View(planVM);

        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {

            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMembership)
            {
                return RedirectToAction(nameof(Index));
            }

            EditPlanViewModel planVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };

            return View(plan);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct)
        {
            var planDB = await planRepo.GetByIdAsync(id);
            if (planDB is null || !planDB.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMembership)
            {
                return RedirectToAction(nameof(Index));
            }
            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;

            var result = await planRepo.UdateAsync(ct);
            if(result > 0)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "Faild to update the plan");
            return View(plan);
        }


    }
}
