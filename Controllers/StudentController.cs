using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DemoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        // Temporary in-memory list
        private static readonly List<TblStudent> Students = new()
        {
            new TblStudent { StdId = 1, Name = "Sonali", Age = 27 },
            new TblStudent { StdId = 2, Name = "Shreya", Age = 28 },
            new TblStudent { StdId = 3, Name = "Priya", Age = 22 },
            new TblStudent { StdId = 4, Name = "Ram", Age = 21 }
        };

        // GET: api/Students
        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok(Students);
        }

        // POST: api/Students
        [HttpPost]
        public IActionResult AddStudent(TblStudent student)
        {
            student.StdId = Students.Count + 1;
            Students.Add(student);
            return Ok(student);
        }
    }
    public class TblStudent
    {
        public int StdId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
    }

}