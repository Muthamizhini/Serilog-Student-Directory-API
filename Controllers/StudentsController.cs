
using Microsoft.AspNetCore.Mvc;
using StudentDirectoryAPI.Models;

namespace StudentDirectoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Arun", Department = "EEE" },
            new Student { Id = 2, Name = "Priya", Department = "CSE" },
            new Student { Id = 3, Name = "Kumar", Department = "ECE" }
        };

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<List<Student>> GetAllStudents()
        {
            _logger.LogInformation("Fetching all students.");

            return Ok(students);
        }

        [HttpGet("{id}")]
        public ActionResult<Student> GetStudentById(int id)
        {
            var student = students.Find(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning("Student with ID {StudentId} not found.", id);
                return NotFound();
            }

            _logger.LogInformation("Student with ID {StudentId} retrieved successfully.", id);

            return Ok(student);
        }

        [HttpPost]
        public ActionResult<Student> AddStudent(Student student)
        {
            try
            {
                students.Add(student);

                _logger.LogInformation("Student {StudentName} added successfully.", student.Name);

                return CreatedAtAction(
                    nameof(GetStudentById),
                    new { id = student.Id },
                    student
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding student.");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.Find(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning("Cannot delete. Student with ID {StudentId} not found.", id);
                return NotFound();
            }

            students.Remove(student);

            _logger.LogInformation("Student with ID {StudentId} deleted successfully.", id);

            return Ok(student);
        }
    }
}
