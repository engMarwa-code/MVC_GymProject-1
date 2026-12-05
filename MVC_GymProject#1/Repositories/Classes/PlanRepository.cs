using Microsoft.EntityFrameworkCore;
using MVC_GymProject_1.Context;
using MVC_GymProject_1.Entities;
using MVC_GymProject_1.Repositories.Interfaces;

namespace MVC_GymProject_1.Repositories.Classes
{
	public class PlanRepository : IPlanRepository
	{
		private GYMDBContext _dbContext;

		public PlanRepository(GYMDBContext dbContext)
		{
			_dbContext = dbContext;
		}
		public async Task<IEnumerable<Plans>> GetAllPlansAsync(CancellationToken ct = default)
		{
			return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
		}

		public async Task<Plans?> GetPlansByIDAsync(int id, CancellationToken ct = default)
		{
			return await _dbContext.Plans.FindAsync([id], ct);
		}

		public async Task<int> UpdatePlansAsync(CancellationToken ct = default)
		{
			try{
				return await _dbContext.SaveChangesAsync(ct);
			}

			catch(DbUpdateException ex)
			{
				Console.WriteLine(ex);
				return 0;
			}
			
		}
	}
}
