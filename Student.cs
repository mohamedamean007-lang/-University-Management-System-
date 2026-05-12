
using System;
using System.Collections.Generic;
using System.Linq;

namespace university_managment_system_oop
{
  internal class Student : Person // subclass of Person
  {
    public string Major { get; set; }
    public double GPA { get; set; }
    public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

   
    public Student() { }

  
    public Student(int id, string name, string email, int age, string major, double gpa)
        : base(id, name, email, age)
    {
      Major = major;
      GPA = gpa;
    }

    
    public Student(int id, string name, string email, int age, string major)
        : base(id, name, email, age)
    {
      Major = major;
      GPA = 0.0;
    }

   
    public void RecalculateGPA()
    {
      var graded = Enrollments
          .Where(e => e.Grade != null)
          .Select(e => e.Grade)
          .ToList();

      if (graded.Count == 0)
      {
        GPA = 0.0;
        return;
      }

      double totalPoints = 0;
      int totalCredits = 0;

      foreach (Grade g in graded)
      {
        totalPoints += g.GradePoints * g.Course.CreditHours;
        totalCredits += g.Course.CreditHours;
      }

      GPA = totalCredits > 0 ? Math.Round(totalPoints / totalCredits, 2) : 0.0;
    }

   
    public string GpaLabel()
    {
      if (GPA >= 3.7) return "[A  - Excellent]";
      if (GPA >= 3.0) return "[B  - Good]";
      if (GPA >= 2.0) return "[C  - Average]";
      if (GPA >= 1.0) return "[D  - Below Average]";
      return "[F  - Failing / Not graded]";
    }
  }
}

