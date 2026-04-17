using System.ComponentModel.DataAnnotations;

namespace CineAimane.Models
{
	public class ReservationSeat
	{
		[Key]
		public int Id { get; set; }
		
		[Required]
		public int ReservationId { get; set; }
		public virtual Reservation Reservation { get; set; }
		
		[Required]
		public int SeatId { get; set; }
		public virtual Seat Seat { get; set; }
	}
}
