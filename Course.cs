using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using university_management_system_oop;

namespace university_managment_system_oop
{
  internal class Course 
  {
    private int creditHours;
    public string CourseCode { get; set; }
    public string CourseName { get; set; }
    public int MaxStudents { get; set; }
    public Doctor Instructor { get; set; }

    public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();


    public int CreditHours
    {
      get { return creditHours; }
      set { creditHours = value > 0 ? value : 3; }
    }

    public Course()
    {
    }

    public Course(string courseCode, string courseName, int creditHours, int maxStudents, Doctor instructor)
    {
      CourseCode = courseCode;
      CourseName = courseName;
      CreditHours = creditHours;
      MaxStudents = maxStudents;
      Instructor = instructor;
    }

      public void DisplayInfo()
      {
        Console.WriteLine($"Course Code: {CourseCode}");
        Console.WriteLine($"Course Name: {CourseName}");
        Console.WriteLine($"Credit Hours: {CreditHours}");
        Console.WriteLine($"Max Students: {MaxStudents}");
        Console.WriteLine($"Instructor: {Instructor?.Name ?? "TBA"}");
        Console.WriteLine($"Enrolled Students: {Enrollments.Count}");
    }
  }
}
