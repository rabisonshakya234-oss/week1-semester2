using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace week1.Entities
{
	public class ModuleInstructor
	{
		[Key]
		public int Id { get; set; }
		public int ModuleId { get; set; }
		public int InstructorId { get; set; }
		[ForeignKey(nameof(ModuleId))]
		public Module Module { get; set; }
		[ForeignKey(nameof(InstructorId))]
		public Instructor Instructor { get; set; }
	}
}
