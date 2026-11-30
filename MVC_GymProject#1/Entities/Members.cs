namespace MVC_GymProject_1.Entities
{
	public class Members:GYMUser
	{
		public DateTime JoinDate { get; set; }

		public string Photo { get; set; } = null!;

		public ICollection<MemberShip> MemberShipsatMember { get; set; } = new List<MemberShip>();

	}
}
