using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_GymProject_1.Entities
{
	public class MemberShip
	{
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }

		public Members Member { get; set; } = null!;
		[Key]
		public int MemberId { get; set; }
		public Plans Plan { get; set; } = null!;
		[Key]
		public int PlanId { get; set; }

		[NotMapped]
		public string status=>StartDate> DateTime.Now ? "Upcoming" : EndDate > DateTime.Now ? "Active" : "Expired";
	}
}
