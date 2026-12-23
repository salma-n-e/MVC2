using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;
using MVC2.Contexts;
namespace MVC2.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContexts dbContexts = new GymDbContexts();
     
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await dbContexts.Plans.AsNoTracking().ToListAsync(ct);
            return View(plans);
        }
    }
}
