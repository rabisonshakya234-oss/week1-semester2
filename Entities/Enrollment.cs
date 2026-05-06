using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace week1.Entities
{
	public class Enrollment
	{
		[Key]
		public int Id { get; set; }
		public int StudentId { get; set; }
		public int CourseId { get; set; }
		public DateOnly EnrolledDate { get; set; }
		[ForeignKey(nameof(StudentId))]
		public Student Student { get; set; }
		[ForeignKey(nameof(CourseId))]
		public Course Course { get; set; }
	}
}
