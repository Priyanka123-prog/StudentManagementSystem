using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Model;

namespace StudentManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentDbContext _context;
        public StudentController(StudentDbContext context)
        {
            _context=context;
        }
        [HttpGet]
        public async Task<IActionResult> getStudents()
        {
            var students = await _context.students
                .AsNoTracking()
                .Select(s =>new
                {
                    s.StudentId,
                    s.StudentName,
                    s.StudentEmail,
                    s.StudentDOB,
                    s.StudentAddress,
                    s.StudentMobileNo
                })
                .ToListAsync();
            if (students==null)
            {
                return NotFound("No Record Found");
            }
            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getStudent(int id)
        {
            var student = await _context.students
                .AsNoTracking()
                .Where(s => s.StudentId == id)
                .Select(s => new
                {
                    s.StudentId,
                    s.StudentName,
                    s.StudentEmail,
                    s.StudentDOB,
                    s.StudentAddress,
                    s.StudentMobileNo
                })
                .FirstOrDefaultAsync();
            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> createStudent(Student student)
        {
            var studentData=await _context.students.AnyAsync(s=>s.StudentEmail==student.StudentEmail);
            if (studentData)
            {
                return BadRequest("Student record already exist");
            }
            _context.students.Add(student);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Message="Data Added Successfully",
                Student=student
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> updateStudent(Student student,int id)
        {
            var studentData=await _context.students.FindAsync(id);
            if (studentData == null)
            {
                return NotFound("Not Found");
            }
            studentData.StudentAddress = student.StudentAddress;
            studentData.StudentDOB = student.StudentDOB;
            studentData.StudentEmail = student.StudentEmail;
            studentData.StudentMobileNo = student.StudentMobileNo;
            studentData.StudentName = student.StudentName;

            _context.students.Update(studentData);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message="Record Updated Successfully",
                Student= student
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> deleteStudent(int id)
        {
            var studentData = await _context.students.FindAsync(id);
            if (studentData == null)
            {
                return NotFound("Not Found");
            }
            _context.students.Remove(studentData);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Message="Data Deleted Successfully"
            });
        }
    }
}
