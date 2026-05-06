using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using week1.Entities;

namespace week1.Data.DB
{
	public class AppDBContext : IdentityDbContext<User>
	{

		public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
		{

		}

		/* The line `public DbSet<Course> Courses { get; set; }` in the `AppDBContext` class is defining a property named `Courses` of type `DbSet<Course>`. */
		public DbSet<Course> Courses { get; set; }
		public DbSet<Module> Modules { get; set; }
		public DbSet<Instructor> Instructors { get; set; }

		public DbSet<Student> Students { get; set; }

		public DbSet<Enrollment> Enrollments { get; set; }

		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);
			builder.Entity<User>().ToTable("Users");
			builder.Entity<IdentityRole>().ToTable("Roles");

			List<IdentityRole> roles = new List<IdentityRole>
			{
			  new IdentityRole
			  {
				  Id = "5618511f-4cc0-4db5-a936-1c37835c1d4f",
				  Name = "Admin",
				  NormalizedName = "ADMIN",
				  ConcurrencyStamp = ""
			  },
			  new IdentityRole
			  {
				  Id = "8e6cce0c-063e-4145-88c2-8be5512c08d5",
				  Name = "Instructor",
				  NormalizedName = "INSTRUCTOR",
				  ConcurrencyStamp = ""
			  },
			  new IdentityRole
			  {
				  Id = "67fe5857-36f2-421e-b604-defc258b34f5",
				  Name = "Student",
				  NormalizedName = "STUDENT",
				  ConcurrencyStamp = ""
			  }
			};

			builder.Entity<IdentityRole>().HasData(roles);
		}
	}
}
