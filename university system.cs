using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using university_management_system_oop;

namespace university_managment_system_oop
{
  internal class university_system
  {
    private List<Doctor> doctors = new List<Doctor>();
    private List<Student> students = new List<Student>();
    private List<Course> courses = new List<Course>();
    private List<Enrollment> enrollments = new List<Enrollment>();

    private int nextDoctorId = 1;
    private int nextStudentId = 241001;
    private int nextEnrollmentId = 1;

    static void header()
    {
      Console.WriteLine("=========================================================================================");
      Console.WriteLine("                       Welcome to the University Management System                       ");
      Console.WriteLine("=========================================================================================");
    }

    static void divider()
    {
      Console.WriteLine("----------------------------------------------------------------------------------------");
    }

    static void success(string message)
    {
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine($"  {message}");
      Console.ResetColor();
    }

    static void error(string message)
    {
      Console.ForegroundColor = ConsoleColor.Red;
      Console.WriteLine($"  {message}");
      Console.ResetColor();
    }

    static void print(string message)
    {
      Console.WriteLine(message);
    }


    static string askName(string message)
    {
      while (true)
      {
        Console.Write(message);
        string input = Console.ReadLine()?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(input))
        {
          error("Name cannot be empty. Please enter a valid name.");
        }
        else if (!Regex.IsMatch(input, @"^[a-zA-Z\s]+$"))
        {
          error("Name must contain letters only (no numbers or special characters).");
        }
        else
        {
          return input;
        }
      }
    }

   
    static string askEmail(string message)
    {
      while (true)
      {
        Console.Write(message);
        string input = Console.ReadLine()?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(input))
        {
          error("Email cannot be empty. Please enter a valid email address.");
        }
        else if (!Regex.IsMatch(input, @"^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}$"))
        {
          error("Invalid email format. Please enter an email like: name@gmail.com");
        }
        else
        {
          return input;
        }
      }
    }


    static string askText(string message)
    {
      while (true)
      {
        Console.Write(message);
        string input = Console.ReadLine()?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(input))
        {
          error("This field cannot be empty. Please enter a value.");
        }
        else
        {
          return input;
        }
      }
    }

    static int askInt(string message, int minValue = 0, int maxValue = int.MaxValue)
    {
      while (true)
      {
        Console.Write(message);
        string input = Console.ReadLine()?.Trim() ?? string.Empty;
        if (int.TryParse(input, out int value))
        {
          if (value >= minValue && value <= maxValue)
            return value;
          else
            error($"Please enter a number between {minValue} and {maxValue}.");
        }
        else
        {
          error("Invalid input. Please enter a valid whole number.");
        }
      }
    }

    static double askDouble(string message, double minValue = 0, double maxValue = double.MaxValue)
    {
      while (true)
      {
        Console.Write(message);
        string input = Console.ReadLine()?.Trim() ?? string.Empty;
        if (double.TryParse(input, out double value))
        {
          if (value >= minValue && value <= maxValue)
            return value;
          else
            error($"Please enter a number between {minValue} and {maxValue}.");
        }
        else
        {
          error("Invalid input. Please enter a valid number.");
        }
      }
    }

    static void pause()
    {
      Console.WriteLine();
      Console.WriteLine("Press any key to continue...");
      Console.ReadLine();
    }


    public void Run()
    {
      SeedData();
      header();
      print("  This is a simple university management system built with OOP principles.");
      print("  You can manage doctors, students, courses, and enrollments.");
      print("  Use the menu options to perform different actions.");
      pause();

      while (true)
      {
        Console.Clear();
        header();
        print("  Menu:");
        print("  1. Manage Doctors");
        print("  2. Manage Students");
        print("  3. Manage Courses");
        print("  4. Manage Enrollments");
        print("  5. Exit");
        int choice = askInt("  Please select an option (1-5): ", 1, 5);
        switch (choice)
        {
          case 1: DoctorMenu(); break;
          case 2: StudentMenu(); break;
          case 3: CourseMenu(); break;
          case 4: EnrollmentMenu(); break;
          case 5:
            print("  Thank you for using the University Management System. Goodbye!");
            return;
          default:
            error("Invalid choice. Please select a valid option.");
            break;
        }
      }
    }

    // ── Doctor Menu

    void DoctorMenu()
    {
      while (true)
      {
        Console.Clear();
        header();
        print("  Doctor Management:");
        print("  1. Add Doctor");
        print("  2. View Doctors");
        print("  3. Back to Main Menu");
        int choice = askInt("  Please select an option (1-3): ", 1, 3);
        switch (choice)
        {
          case 1: AddDoctor(); break;
          case 2: ViewDoctors(); break;
          case 3: return;
          default: error("Invalid choice."); break;
        }
      }

      void AddDoctor()
      {
        Console.Clear();
        header();
        print("  Add a new doctor:");
        string name = askName("  Name : ");
        string email = askEmail("  Email : ");
        int age = askInt("  Age : ", 18, 100);
        string department = askName("  Department : ");
        double salary = askDouble("  Salary : ", 0);

        Doctor newDoctor = new Doctor(nextDoctorId++, name, email, age, department, salary);
        doctors.Add(newDoctor);
        success($"Doctor '{name}' added successfully with ID {newDoctor.Id}.");
        pause();
      }

      void ViewDoctors()
      {
        Console.Clear();
        header();
        print("  Doctors:");
        divider();
        if (doctors.Count == 0)
        {
          print("  • No doctors found.");
        }
        else
        {
          foreach (var d in doctors)
          {
            print($"    ID         : {d.Id}");
            print($"    Name       : {d.Name}");
            print($"    Email      : {d.Email}");
            print($"    Age        : {d.Age}");
            print($"    Department : {d.Department}");
            print($"    Salary     : {d.Salary:C}");
            print($"    Courses    : {d.Courses.Count}");
            divider();
          }
        }
        pause();
      }
    }

    // ── Student Menu

    void StudentMenu()
    {
      while (true)
      {
        Console.Clear();
        header();
        print("  Student Management:");
        print("  1. Add Student");
        print("  2. View Students");
        print("  3. Back to Main Menu");
        int choice = askInt("  Please select an option (1-3): ", 1, 3);
        switch (choice)
        {
          case 1: AddStudent(); break;
          case 2: ViewStudents(); break;
          case 3: return;
          default: error("Invalid choice."); break;
        }
      }

      void AddStudent()
      {
        Console.Clear();
        header();
        print("  Add a new student :");
        string name = askName("  Name : ");
        string email = askEmail("  Email : ");
        int age = askInt("  Age : ", 18, 100);
        string major = askName("  Major : ");
        double gpa = askDouble("  GPA : ", 0, 4);

        Student newStudent = new Student(nextStudentId++, name, email, age, major, gpa);
        students.Add(newStudent);
        success($"Student '{name}' added successfully with ID {newStudent.Id}.");
        pause();
      }

      void ViewStudents()
      {
        Console.Clear();
        header();
        print("  Students:");
        divider();
        if (students.Count == 0)
        {
          print("  • No students found.");
        }
        else
        {
          foreach (var s in students)
          {
            print($"    ID    : {s.Id}");
            print($"    Name  : {s.Name}");
            print($"    Email : {s.Email}");
            print($"    Age   : {s.Age}");
            print($"    Major : {s.Major}");
            print($"    GPA   : {s.GPA:F2}");
            divider();
          }
        }
        pause();
      }
    }

    // ── Course Menu

    void CourseMenu()
    {
      while (true)
      {
        Console.Clear();
        header();
        print("  Course Management:");
        print("  1. Add Course");
        print("  2. View Courses");
        print("  3. Back to Main Menu");
        int choice = askInt("  Please select an option (1-3): ", 1, 3);
        switch (choice)
        {
          case 1: AddCourse(); break;
          case 2: ViewCourses(); break;
          case 3: return;
          default: error("Invalid choice."); break;
        }
      }

      void AddCourse()
      {
        Console.Clear();
        header();
        print("  Add a new course:");
        string courseCode = askText("  Course Code : ");
        string courseName = askText("  Course Name : ");
        int creditHours = askInt("  Credit Hours : ", 1, 10);
        int maxStudents = askInt("  Max Students : ", 1, 100);

        Doctor instructor = null;
        if (doctors.Count > 0)
        {
          print("  Select an instructor:");
          for (int i = 0; i < doctors.Count; i++)
            print($"    {i + 1}. {doctors[i].Name}");
          int instructorChoice = askInt($"  Please select an instructor (1-{doctors.Count}): ", 1, doctors.Count);
          instructor = doctors[instructorChoice - 1];
        }
        else
        {
          print("  No doctors available. The course will be created without an instructor.");
        }

        Course newCourse = new Course(courseCode, courseName, creditHours, maxStudents, instructor);
        courses.Add(newCourse);
        if (instructor != null)
          instructor.Courses.Add(newCourse);

        success($"Course '{courseName}' added successfully with code {courseCode}.");
        pause();
      }

      void ViewCourses()
      {
        Console.Clear();
        header();
        print("  Courses:");
        divider();
        if (courses.Count == 0)
        {
          print("  • No courses found.");
        }
        else
        {
          foreach (var c in courses)
          {
            print($"    Code        : {c.CourseCode}");
            print($"    Name        : {c.CourseName}");
            print($"    Credit Hrs  : {c.CreditHours}");
            print($"    Enrolled    : {c.Enrollments.Count} / {c.MaxStudents}");
            print($"    Instructor  : {(c.Instructor != null ? c.Instructor.Name : "None")}");
            divider();
          }
        }
        pause();
      }
    }

    // ── Enrollment Menu

    void EnrollmentMenu()
    {
      while (true)
      {
        Console.Clear();
        header();
        print("  Enrollment Management:");
        print("  1. Enroll Student in Course");
        print("  2. View Enrollments");
        print("  3. Back to Main Menu");
        int choice = askInt("  Please select an option (1-3): ", 1, 3);
        switch (choice)
        {
          case 1: EnrollStudent(); break;
          case 2: ViewEnrollments(); break;
          case 3: return;
          default: error("Invalid choice."); break;
        }
      }

      void EnrollStudent()
      {
        Console.Clear();
        header();
        print("  Enroll a student in a course:");

        if (students.Count == 0) { print("  • No students available to enroll."); pause(); return; }
        if (courses.Count == 0) { print("  • No courses available for enrollment."); pause(); return; }

        print("  Select a student:");
        for (int i = 0; i < students.Count; i++)
          print($"    {i + 1}. {students[i].Name}");
        int studentChoice = askInt($"  Please select a student (1-{students.Count}): ", 1, students.Count);
        Student selectedStudent = students[studentChoice - 1];

        print("  Select a course:");
        for (int i = 0; i < courses.Count; i++)
          print($"    {i + 1}. {courses[i].CourseName}");
        int courseChoice = askInt($"  Please select a course (1-{courses.Count}): ", 1, courses.Count);
        Course selectedCourse = courses[courseChoice - 1];

        if (selectedCourse.Enrollments.Count >= selectedCourse.MaxStudents)
        {
          error("This course is already full. Please select another course.");
          pause();
          return;
        }

        Enrollment newEnrollment = new Enrollment(nextEnrollmentId++, selectedStudent, selectedCourse);
        enrollments.Add(newEnrollment);
        selectedStudent.Enrollments.Add(newEnrollment);
        selectedCourse.Enrollments.Add(newEnrollment);
        success($"Student '{selectedStudent.Name}' enrolled in '{selectedCourse.CourseName}' successfully.");
        pause();
      }

      void ViewEnrollments()
      {
        Console.Clear();
        header();
        print("  Enrollments:");
        divider();
        if (enrollments.Count == 0)
        {
          print("  • No enrollments found.");
        }
        else
        {
          foreach (var e in enrollments)
          {
            print($"    Enrollment ID : {e.Id}");
            print($"    Student       : {e.Student.Name}  (ID: {e.Student.Id})");
            print($"    Course        : {e.Course.CourseName}  ({e.Course.CourseCode})");
            print($"    Grade         : {(e.Grade != null ? e.Grade.ToString() : "Not graded yet")}");
            divider();
          }
        }
        pause();
      }
    }


    void SeedData()
    {
      Doctor p1 = new Doctor(nextDoctorId++, "Dr. Haytham", "Haytham@uni.com", 45, "Computer Engineering", 15000);
      Doctor p2 = new Doctor(nextDoctorId++, "Dr. Sara", "sara@uni.com", 38, "Mathematics", 13000);
      doctors.Add(p1);
      doctors.Add(p2);

      Course c1 = new Course("CS101", "Object Oriented Programming", 3, 30, p1);
      Course c2 = new Course("MA101", "Calculus IV", 3, 25, p2);
      Course c3 = new Course("CS201", "Data Structures", 3, 30, p1);
      courses.Add(c1); courses.Add(c2); courses.Add(c3);
      p1.Courses.Add(c1); p1.Courses.Add(c3);
      p2.Courses.Add(c2);

      Student s1 = new Student(nextStudentId++, "Shahd", "shahd@uni.com", 20, "Computer Science");
      Student s2 = new Student(nextStudentId++, "Maged", "maged@uni.com", 21, "Computer Science");
      Student s3 = new Student(nextStudentId++, "Ameen", "ameen@uni.com", 19, "Computer Engineering");
      students.Add(s1); students.Add(s2); students.Add(s3);

      void Enroll(Student st, Course co)
      {
        Enrollment en = new Enrollment(nextEnrollmentId++, st, co);
        enrollments.Add(en);
        st.Enrollments.Add(en);
        co.Enrollments.Add(en);
      }

      Enroll(s1, c1); Enroll(s1, c2);
      Enroll(s2, c1); Enroll(s2, c3);
      Enroll(s3, c2);

      s1.Enrollments[0].Grade = new Grade(88, 100, c1);
      s1.Enrollments[1].Grade = new Grade(75, 100, c2);
      s2.Enrollments[0].Grade = new Grade(92, 100, c1);
      s3.Enrollments[0].Grade = new Grade(95, 100, c2);

      s1.RecalculateGPA();
      s2.RecalculateGPA();
      s3.RecalculateGPA();
    }
  }
}