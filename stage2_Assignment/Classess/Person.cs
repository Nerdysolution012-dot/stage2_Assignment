using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stage2_Assignment.Classess;


public class Person
{
    public string Name { get; set; }

    private int _age;
    public string City { get; set; }

    public int Age
    {
        get { return _age; }

        set
        {
            if (value < 0)
            {
                // throw new ArgumentOutOfRangeException(nameof(value), value, "Age cannot be less than zero.")
                throw new ArgumentException("Age must not be negative.");


            }
            _age = value;
        }
    }

    public Person()
    {
        Name = "Unknown";
        Age = 0;
        City = "Not set";
    }

    public Person(string name, int age, string city)
    {
        Name = name;
        Age = age;
        City = city;
    }

    public void Print()
    {
        Console.WriteLine($"Hi my name is {Name},I am {Age} years old and I live in {City}");
    }



}
