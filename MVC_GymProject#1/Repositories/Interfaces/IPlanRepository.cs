using MVC_GymProject_1.Entities;

namespace MVC_GymProject_1.Repositories.Interfaces
{
	public interface IPlanRepository
	{
		Task<IEnumerable<Plans>> GetAllPlansAsync(CancellationToken ct=default);
		Task<Plans?> GetPlansByIDAsync(int id,CancellationToken ct = default);
		Task<int> UpdatePlansAsync(CancellationToken ct = default);
	}
}
