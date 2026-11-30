using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GymProject_1.Context;

namespace MVC_GymProject_1.Controllers
{
	public class PlansController : Controller
	{
		private GYMDBContext dbContext = new();
		public IActionResult IndexTest()
		{
			return View();
		}

		public async Task<IActionResult> Index()
		{
			var plans = await dbContext.Plans.ToListAsync();
			return View(plans);
		}
	}
}
