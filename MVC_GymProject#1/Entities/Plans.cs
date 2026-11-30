namespace MVC_GymProject_1.Entities
{
	public class Plans
	{
		public int ID { get; set; }
		public string Name { get; set; } = null!;
		public string Description { get; set; } = null!;

		public int DurationDates { get; set; }

		public decimal Price { get; set; }

		public bool IsActive { get; set; }

		public ICollection<MemberShip> MemberShipsatPlans { get; set; } = new List<MemberShip>();
	}
}
