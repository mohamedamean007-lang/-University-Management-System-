using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace university_managment_system_oop
{
  internal class Person  // parent class  
  {
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public int Age { get; set; }

    public Person()
    { 
    }
    public Person(int id, string name, string email, int age)
    {
      Id = id;
      Name = name;
      Email = email;
      Age = age;
    }

    public virtual void DisplayInfo()
    {
      Console.WriteLine($"ID: {Id}");
      Console.WriteLine($"Name: {Name}");
      Console.WriteLine($"Email: {Email}");
      Console.WriteLine($"Age: {Age}");
    }
  }
}
