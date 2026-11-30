using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_GymProject_1.Entities;

namespace MVC_GymProject_1.Configurations
{
	public class MemberShipConfiguration:IEntityTypeConfiguration<MemberShip>
	{
		public void Configure(EntityTypeBuilder<MemberShip> builder)
		{
			builder.Property(x=>x.StartDate).HasDefaultValueSql("getdate()");
			builder.HasKey(a => new { a.MemberId, a.PlanId });
			builder.HasOne(a=>a.Plan).WithMany(a => a.MemberShipsatPlans).HasForeignKey(a => a.PlanId).OnDelete(DeleteBehavior.Restrict);
			builder.HasOne(a => a.Member).WithMany(a => a.MemberShipsatMember).HasForeignKey(a => a.MemberId).OnDelete(DeleteBehavior.Restrict);
		}

	}
}
