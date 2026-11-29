using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mvc2.Context;

namespace mvc2.Controllers
{
    public class PlanController : Controller
    {
        private GymDbContext Context =new GymDbContext();
        public IActionResult IndexTest()
        {
            return View();
        }
        public  async Task <IActionResult> Index() {
            var Plans =await Context.Plans.ToListAsync();
            return View(Plans);
        }

    }
}
