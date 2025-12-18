using Microsoft.AspNetCore.Mvc;

namespace MVC_Feane.Controllers
{
	public class MenuController : Controller
	{
		public IActionResult Index()
		{
			return View("Index");
		}
	}
}
