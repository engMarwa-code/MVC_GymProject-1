namespace MVC_GymProject_1.Entities
{
	public class GYMUser
	{
		public int Id { get; set; }
		public string fullName { get; set; } = null!;
		public string email { get; set; } = null!;

		public string phone { get; set; } = null!;
		public Address Address { get; set; } = null!;
		 
		public DateOnly DateOfBirth { get; set; }

		public Gender Gender { get; set; }
	}
}
