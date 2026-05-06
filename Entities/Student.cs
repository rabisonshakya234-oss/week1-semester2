using System.ComponentModel.DataAnnotations;

namespace week1.Entities
{
	public class Student
	{
		[Key]
		public int Id { get; set; }
		public string FirstName {  get; set; } = null!;
		public string LastName { get; set; } = null!;
		public DateTime DateOfBirth { get; set; }
		public int Phone {  get; set; }
		public string Email { get; set; } = null!;
	}
}
