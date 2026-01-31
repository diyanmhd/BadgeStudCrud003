using BadgeStudCrud003.Models;

namespace BadgeStudCrud003.Services
{
    public class StudentService: IStudentService
    {
        private readonly List<Student> _students = new List<Student>();
        public List<Student> GetAll()
        {
            return _students;
        }
        public Student GetById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }
        public void Add(Student student)
        {
           _students.Add(student);
        }
        public void Update(Student student)
        {
            var existingStudent = _students.FirstOrDefault(s => s.Id == student.Id);
            if (existingStudent != null)
            {
                existingStudent.Name = student.Name;
                existingStudent.Marks = student.Marks;
            }
        }
        public void Delete(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                _students.Remove(student);
            }
        }
    }
}
