using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using week1.Entities;

namespace week1.Controllers
{
	[ApiController]
	[Route("[controller]")]
	public class StudentsController(IConfiguration config) : ControllerBase
	{

		private List<Student> _students = [];



		// POST: students/add
		[HttpPost("add")]
		public ActionResult<string> Add(Student student)
		{
			_students.Add(student);
			return Ok("Student has been added.");
		}

		//  URL: GET: students/add
		[HttpGet("getbyid/{id:int}")]
		public ActionResult<Student> GetById(int id)
		{
			Student? student = _students.FirstOrDefault(s => s.Id == id);
			if (student == null)
			{
				return NotFound($"Student having id {id} is not found");
			}
			return Ok(student);
		}

		[HttpPut("update/{id:int}")]
		public ActionResult<Student> Update(int id, Student updatedStudent)
		{
			Student? student = _students.FirstOrDefault(s => s.Id == id);
			if (student == null)
			{
				return NotFound($"Student having id {id} is not found");
			}
			return Ok("Student is updated successfully");
		}
        

		[HttpDelete("delete/{id:int}")]
		public ActionResult<Student> Delete(int id)
		{
           	Student? student = _students.FirstOrDefault(s => s.Id == id);
			if (student == null)
			{
				return NotFound($"Student having id {id} is not found");
			}
			_students.Remove(student);
			return Ok("Studnet is deleted sucessfully deleted");
		}

		[HttpGet("getall")]
		public List<Student> GetStudentsName()
		{
			return _students;

		}

		[HttpGet("settings")]
		public ActionResult<Student> GetStudentFromSetting(IOptions<Student> options)
		{
			// int id = Convert.ToInt32(config["Student:Id"]);
			// string name = config["Student:Name"]!;
			// string email = config["Student:Email"]!;
			// int age = Convert.ToInt32(config["Student:Age"]);

			// return Ok(new { id, name, email, age });

			Student student = options.Value;
			return Ok(student);
		}
			
		[HttpGet("getstudent/{id}")]
		public Student GetStudentById(int id)
		{
			try
			{
				return _students[id];
			}
			catch (Exception)
			{
				return null;
			}
		}
	}
}
