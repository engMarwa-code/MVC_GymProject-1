using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_GymProject_1.Entities;

namespace MVC_GymProject_1.Configurations
{
	public class TrainersConfiguration:GYMUserConfiguration<Trainers>,IEntityTypeConfiguration<Trainers>
	{
		public new void Configure(EntityTypeBuilder<Trainers> builder)
		{ 
			builder.Property(x=>x.HireDate).HasDefaultValueSql("getdate()");
			base.Configure(builder);
		}
	}
}
