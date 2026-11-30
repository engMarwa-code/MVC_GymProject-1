using Microsoft.EntityFrameworkCore;
using MVC_GymProject_1.Entities;

namespace MVC_GymProject_1.Configurations
{
	public class SessionConfiguration:IEntityTypeConfiguration<Sessions>
	{
		public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Sessions> builder)
		{
			builder.Property(x => x.StartTime).HasDefaultValueSql("getdate()");
			builder.HasOne(x => x.Trainer).WithMany(x => x.Sessions).OnDelete(DeleteBehavior.Restrict);
			builder.ToTable(t =>
			{
				t.HasCheckConstraint("SessionCapacity", "Capacity between 1 and 25");
				t.HasCheckConstraint("SessionEndDate", "EndTime>StartTime");
			});
		}
	
	}
}
