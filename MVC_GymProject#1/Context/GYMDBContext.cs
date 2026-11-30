using Microsoft.EntityFrameworkCore;
using MVC_GymProject_1.Entities;
using System.Reflection;

namespace MVC_GymProject_1.Context
{

	public class GYMDBContext:DbContext
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB7;DataBase=GYMDB;Trusted_Connection=True;TrustServerCertificate=True");
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
		}

		DbSet<Members> Members { get; set; }
		DbSet<Trainers> Trainers { get; set; }
		DbSet<Plans> Plans { get; set; }
		DbSet<Sessions> Sessions { get; set; }
		DbSet<MemberShip> MembersAtPlans { get; set; }
	}
}
