using System;
using System.Collections.Generic;
using System.Xml.Linq;
using university_managment_system_oop;

namespace university_management_system_oop
{
  internal class Doctor : Person
  {
    
    public string Department { get; set; }
    public double Salary { get; set; }
    public List<Course> Courses { get; set; } = new List<Course>();

   


    public Doctor() { }
    public Doctor(int id, string name, string email, int age,
                  string department, double salary)
        : base(id, name, email, age)
    {
      Department = department;
      Salary = salary;
    }

    

    public void AssignCourse(Course course)
    {
      if (course == null) return;
      if (!Courses.Contains(course))
        Courses.Add(course);
    }

  
    public void RemoveCourse(Course course)
    {
      if (course == null) return;
      Courses.Remove(course);
    }

   
    public void DisplayCourses()
    {
      if (Courses.Count == 0)
      {
        Console.WriteLine("  No courses assigned.");
        return;
      }

      Console.WriteLine("  Courses taught:");
      foreach (var course in Courses)
        Console.WriteLine("    - " + course.CourseName);
    }

   
    public override void DisplayInfo()
    {
      base.DisplayInfo();                                 
      Console.WriteLine("  Department : " + Department);
      Console.WriteLine("  Salary     : " + Salary.ToString("C"));
      Console.WriteLine("  Courses    : " + Courses.Count);
    }

    
    public override string ToString()
    {
      return $"Dr. {Name} | {Department} | {Salary:C} | Courses: {Courses.Count}";
    }
  }
}