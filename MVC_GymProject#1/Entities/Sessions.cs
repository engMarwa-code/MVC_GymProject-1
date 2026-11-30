namespace MVC_GymProject_1.Entities
{
	public class Sessions
	{
		public int ID { get; set; }
		public string Description { get; set; } = null!;
		public int capacity { get; set; }
		public DateTime StartTime { get; set; }
		public DateTime EndTime { get; set; }

		public Trainers Trainer { get; set; } = null!;
		public int TrainerId { get; set; }
	}
}
