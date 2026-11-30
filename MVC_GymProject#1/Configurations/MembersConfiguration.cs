using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_GymProject_1.Entities;

namespace MVC_GymProject_1.Configurations
{
	public class MembersConfiguration : GYMUserConfiguration<Members>, IEntityTypeConfiguration<Members>
	{
		public new void Configure(EntityTypeBuilder<Members> builder)
		{
			builder.Property(x => x.JoinDate).HasDefaultValueSql("getdate()");
			base.Configure(builder);
		}
	}
}
