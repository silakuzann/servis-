using servis.Models;
namespace servis.services{
    public class StudentService : lStudentService
    {
        private List<Student> _students=new List<Student>();
        public List<Student> GetAll()=> _students;
        public void Add(Student student)
        {
            _students.Add(student);
        }
        public void Delete(int id)
        {
            var student=_students.FirstOrDefault(x=>x.id==id);
            if (student!=null)
            _students.Remove(student);
        }

    }
}