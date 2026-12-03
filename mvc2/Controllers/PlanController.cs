using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mvc2.Context;
using mvc2.Entities;
using mvc2.Repositories.Classes;
using mvc2.Repositories.Interface;
using mvc2.ViewModels.Plan;

namespace mvc2.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepositories planRepo;
        private readonly IMemberShipRepository memberShipRepo;

        public PlanController(IPlanRepositories planRepo, IMemberShipRepository memberShipRepo)
        {
            this.planRepo = planRepo;
            this.memberShipRepo = memberShipRepo;
        }
        public async Task<IActionResult> Index() {

            var Plans = await planRepo.GetAllAsync();
            var planVM = Plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDate = P.DurationDate,
                Price = P.Price,
                IsActive = P.IsActive
            });
            return View(planVM);
        }
        #region Edit Actions
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct=default){
        var Plan=await planRepo.GetByIdAsync(id,ct);
            if (Plan is null||!Plan.IsActive) {

                return RedirectToAction(nameof(Index));
            }

            var HasMemberShips = await memberShipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate>DateTime.Now,ct);
            if (HasMemberShips)
            {
                return RedirectToAction(nameof(Index));

            }
            EditPlanViewModel PlanVm = new EditPlanViewModel()
            {
                Name = Plan.Name,
                Price = Plan.Price,
                Description = Plan.Description,
                DurationDate = Plan.DurationDate
            };
            return View(PlanVm);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel  plan, CancellationToken ct)
        {
            var planDB=await planRepo.GetByIdAsync(id);
            if (planDB is null || !planDB.IsActive)
            {

                return RedirectToAction(nameof(Index));
            }

            var HasMemberShips = await memberShipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShips)
            {
                return RedirectToAction(nameof(Index));

            }

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDate = plan.DurationDate;
            planDB.UpdatedAt = DateTime.Now;

          var result=  await planRepo.UpdateAsync(ct);
            if (result > 0)
            {
                return RedirectToAction(nameof(Index));

            }
            ModelState.AddModelError(string.Empty, "Failed To Update Plan , Try Again Later");
            return View(plan);
        }

        #endregion
    }
}
