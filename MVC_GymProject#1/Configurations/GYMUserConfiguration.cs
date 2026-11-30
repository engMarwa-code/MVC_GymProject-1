using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_GymProject_1.Entities;

namespace MVC_GymProject_1.Configurations
{
	public class GYMUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GYMUser
	{
		public void Configure(EntityTypeBuilder<T> builder)
		{
			builder.Property(x => x.fullName).HasColumnType("varchar").HasMaxLength(50);
			builder.Property(x => x.email).HasColumnType("varchar").HasMaxLength(100);
			builder.Property(x => x.phone).HasColumnType("varchar").HasMaxLength(11);
			builder.ComplexProperty(x => x.Address);
			builder.HasIndex(x => x.email).IsUnique();
			builder.HasIndex(x => x.phone).IsUnique();
			builder.ToTable(t =>
			{ 
				t.HasCheckConstraint("GYMUser_EmailCheck", "email LIKE '_%@_%._%'");
				t.HasCheckConstraint("GYMUser_PhoneCheck", "LEN(phone) = 11 AND (phone LIKE '010%' OR phone LIKE '011%' OR phone LIKE '012%' OR phone LIKE '015%')");


			});
		}
	}
}
