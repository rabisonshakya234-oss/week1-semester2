using System.ComponentModel.DataAnnotations;

namespace week1.Entities
{
	public class Instructor
	{
		[Key]
		public int Id { get; set; }
		public string FirstName { get; set; } = null!;
		public string LastName { get; set; } = null!;
		public string Email { get; set; } = null!;
		public DateOnly HireDate { get; set; }


	}
}
