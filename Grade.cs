using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace university_managment_system_oop
{
  internal class Grade
  {
    
    public double Score { get; set; }
    public double MaxScore { get; set; }
    public Course Course { get; set; }

    public double Percentage => MaxScore > 0 ? (Score / MaxScore) * 100 : 0.0;

    public double GradePoints
    {
      get
      {
        if (Percentage >= 90) return 4.0;
        if (Percentage >= 80) return 3.0;
        if (Percentage >= 70) return 2.0;
        if (Percentage >= 60) return 1.0;
        return 0.0;
      }
    }

    public string GradeLabel
    {
      get
      {
        if (Percentage >= 90) return "A";
        if (Percentage >= 80) return "B";
        if (Percentage >= 70) return "C";
        if (Percentage >= 60) return "D";
        return "F";
      }
    }

    
    public Grade() { }

    public Grade(double score, double maxScore, Course course)
    {
      Score = score;
      MaxScore = maxScore;
      Course = course;
    }

  
    public override string ToString()
    {
      return $"{Score}/{MaxScore}  ({Percentage:F1}%)  Grade: {GradeLabel}  GPA Points: {GradePoints:F1}";
    }
  }
}