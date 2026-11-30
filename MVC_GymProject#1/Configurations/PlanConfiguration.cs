using Microsoft.EntityFrameworkCore;
using MVC_GymProject_1.Entities;

namespace MVC_GymProject_1.Configurations
{
	public class PlanConfiguration:IEntityTypeConfiguration<Plans>
	{
		public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Plans> builder)
		{
			
			builder.ToTable(t =>
			{
				t.HasCheckConstraint("PlanDurationCheck", "DurationDates between 1 and 365");
			});
		}
	
	}
}
