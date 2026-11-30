namespace MVC_GymProject_1.Entities
{
	public class Trainers:GYMUser
	{
		public DateTime HireDate { get; set; }

		public Speciality Speciality { get; set; }

		public ICollection<Sessions> Sessions { get; set; } = new List<Sessions>();
	}
}
