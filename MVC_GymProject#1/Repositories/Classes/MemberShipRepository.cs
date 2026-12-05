using Microsoft.EntityFrameworkCore;
using MVC_GymProject_1.Context;
using MVC_GymProject_1.Entities;
using MVC_GymProject_1.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_GymProject_1.Repositories.Classes
{
	public class MemberShipRepository : IMemberShipRepository
	{
		private GYMDBContext _dbContext;
		public MemberShipRepository(GYMDBContext dbContext)
		{
			_dbContext = dbContext;
		}
		public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> Predicate, CancellationToken ct = default)
		{
			return await _dbContext.MembersShips.AnyAsync(Predicate, ct);
			
		}
	}
}
