namespace MVC_Feane
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);
			builder.Services.AddControllersWithViews();
			var app = builder.Build();
			app.UseStaticFiles();
			//app.MapGet("/", () => "Hello World!");
			app.MapDefaultControllerRoute();
			app.Run();
			// Home sehifesini ayirmadim header ve footere cunki nese duz gelmirdiye menu ve aboutla (: amma about ve menu -nu boldum header ve footere viewstart use eledim

		}
	}
}
