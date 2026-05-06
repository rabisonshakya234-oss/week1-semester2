using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using week1.Entities;

namespace week1.Entities
{
	public class Module
	{
		[Key]
		public int Id { get; set; }
		[Required]
		[StringLength(100)]
		public string Title { get; set; } = null!;
		public int Credits { get; set; }
		public int CourseId { get; set; }
		public Course Course { get; set; }  //Navigation property
	}
}
