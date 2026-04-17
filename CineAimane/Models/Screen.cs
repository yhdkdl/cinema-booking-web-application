using System.ComponentModel.DataAnnotations;

namespace CineAimane.Models
{
	public class Screen
	{
		[Key]
		public int Id { get; set; }
		[Required]
		public string Name { get; set; }
		public int TotalSeats { get; set; }
		
		public virtual ICollection<Seat> Seats { get; set; }
		public virtual ICollection<Showtime> Showtimes { get; set; }
	}
}
