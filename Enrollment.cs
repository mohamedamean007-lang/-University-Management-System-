using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace university_managment_system_oop
{
  internal class Enrollment
  {
    public int Id { get; set; }
    public Student Student { get; set; }
    public Course Course { get; set; }

    public Grade Grade { get; set; }
    public Enrollment() { } 

    public Enrollment(int id, Student student, Course course)
    {
      Id = id;
      Student = student;
      Course = course;
    }
  }
}
