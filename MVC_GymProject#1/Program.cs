using Microsoft.EntityFrameworkCore;
using MVC_GymProject_1.Context;
using MVC_GymProject_1.Repositories.Classes;
using MVC_GymProject_1.Repositories.Interfaces;
using MVC_GymProject_1.Services.Classes;
using MVC_GymProject_1.Services.Interfaces;

namespace MVC_GymProject_1
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			#region Services

			builder.Services.AddDbContext<GYMDBContext>(optionsAction =>
			{
				optionsAction.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
			});

			builder.Services.AddScoped<IPlanRepository, PlanRepository>();
			builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();
			builder.Services.AddScoped<IPlanService, PlanService>();
			#endregion


			// Add services to the container.
			builder.Services.AddControllersWithViews();

			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (!app.Environment.IsDevelopment())
			{
				app.UseExceptionHandler("/Home/Error");
				// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
				app.UseHsts();
			}

			app.UseHttpsRedirection();
			app.UseRouting();

			app.UseAuthorization();

			app.MapStaticAssets();
			app.MapControllerRoute(
				name: "default",
				pattern: "{controller=Home}/{action=Index}/{id?}")
				.WithStaticAssets();

			app.Run();
		}
	}
}
