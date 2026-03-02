using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        // In-memory list (acts like a database for this workshop)
        private static readonly List<Student> Students = new()
        {
            new Student { Id = 1, Name = "Ram", Age = 20, Course = "BSc Computing" },
            new Student { Id = 2, Name = "Sita", Age = 22, Course = "BIT" }
        };

        private static bool IsValidStudent(Student s)
        {
            if (s is null) return false;
            if (s.Id <= 0) return false;
            if (string.IsNullOrWhiteSpace(s.Name)) return false;
            if (s.Age <= 0) return false;
            if (string.IsNullOrWhiteSpace(s.Course)) return false;
            return true;
        }

        // GET api/student/getall
        [HttpGet("getall")]
        public ActionResult<List<Student>> GetAllStudents()
        {
            return Ok(Students);
        }

        // GET api/student/{id}
        [HttpGet("{id:int}")]
        public ActionResult<Student> GetStudentById(int id)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);

            if (student is null)
                return NotFound(new { message = $"Student with Id {id} not found." });

            return Ok(student);
        }

        // POST api/student/add
        [HttpPost("add")]
        public ActionResult<Student> AddStudent([FromBody] Student newStudent)
        {
            if (!IsValidStudent(newStudent))
                return BadRequest(new { message = "Invalid student data. Ensure Id>0, Name not empty, Age>0, Course not empty." });

            if (Students.Any(s => s.Id == newStudent.Id))
                return BadRequest(new { message = $"Student with Id {newStudent.Id} already exists." });

            Students.Add(newStudent);

            return Created($"/api/student/{newStudent.Id}", newStudent);
        }

        // PUT api/student/update
        [HttpPut("update")]
        public ActionResult<Student> UpdateStudent([FromBody] Student updatedStudent)
        {
            if (!IsValidStudent(updatedStudent))
                return BadRequest(new { message = "Invalid student data. Ensure Id>0, Name not empty, Age>0, Course not empty." });

            var existing = Students.FirstOrDefault(s => s.Id == updatedStudent.Id);

            if (existing is null)
                return NotFound(new { message = $"Student with Id {updatedStudent.Id} not found." });

            existing.Name = updatedStudent.Name;
            existing.Age = updatedStudent.Age;
            existing.Course = updatedStudent.Course;

            return Ok(existing);
        }

        // DELETE api/student/delete/{id}
        [HttpDelete("delete/{id:int}")]
        public ActionResult DeleteStudent(int id)
        {
            var existing = Students.FirstOrDefault(s => s.Id == id);

            if (existing is null)
                return NotFound(new { message = $"Student with Id {id} not found." });

            Students.Remove(existing);

            return Ok(new { message = $"Student with Id {id} deleted successfully." });
        }
    }
}