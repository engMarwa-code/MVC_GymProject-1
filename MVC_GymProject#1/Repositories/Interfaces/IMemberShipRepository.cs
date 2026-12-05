using MVC_GymProject_1.Entities;
using System.Linq.Expressions;

namespace MVC_GymProject_1.Repositories.Interfaces
{
	public interface IMemberShipRepository
	{
		Task<bool> AnyAsync(Expression<Func<MemberShip,bool>> Predicate, CancellationToken ct = default);
	}
}
