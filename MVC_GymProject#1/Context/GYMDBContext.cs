using Microsoft.EntityFrameworkCore;
using MVC_GymProject_1.Entities;
using System.Reflection;

namespace MVC_GymProject_1.Context
{

	public class GYMDBContext:DbContext
	{
		public GYMDBContext(DbContextOptions<GYMDBContext> options):base(options)
		{

		}
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			//optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;DataBase=GYMDB;Trusted_Connection=True;TrustServerCertificate=True");
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
		}

		public DbSet<Members> Members { get; set; }
		public DbSet<Trainers> Trainers { get; set; }
		public DbSet<Plans> Plans { get; set; }
		public DbSet<Sessions> Sessions { get; set; }
		public DbSet<MemberShip> MembersShips { get; set; }
	}
}
