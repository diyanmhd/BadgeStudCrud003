using BadgeStudCrud003.Models;
using BadgeStudCrud003.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BadgeStudCrud003.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _studentService.GetAll();
            return Ok(students);

        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _studentService.GetById(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }
        [HttpPost]
        public IActionResult Add(Student student)
        {
            _studentService.Add(student);
            return Ok();
        }
        [HttpPut]
        public IActionResult Update(Student student)
        {
            var existingStudent = _studentService.GetById(student.Id);
            if (existingStudent == null)
            {
                return NotFound();
            }
            _studentService.Update(student);
            return Ok();
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existingStudent = _studentService.GetById(id);
            if (existingStudent == null)
            {
                return NotFound();
            }
            _studentService.Delete(id);
            return Ok();
        }
    }
}
