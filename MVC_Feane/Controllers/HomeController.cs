using Microsoft.AspNetCore.Mvc;

namespace MVC_Feane.Controllers
{
	public class HomeController : Controller
	{
		public IActionResult Index()
		{
			return View("Index");
		}
	}
}
