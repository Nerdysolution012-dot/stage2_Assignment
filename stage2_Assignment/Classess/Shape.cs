using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stage2_Assignment.Classess;

public abstract class Shape
{
    public string Colour { get; set; }
    public abstract double Area();

    public Shape(string colour)
    {
        Colour = colour;
    }
    public void Describe()
    {
        Console.WriteLine($"I am a {Colour} shape with area {Area():F2}.");

    }
}

public class Circle : Shape
{
    private readonly double _radius;
    public Circle(double radius, string colour) : base(colour)
    {

        _radius = radius;
    }

    public override double Area()
    {
        return Math.PI * _radius * _radius;
    }
}

public class Rectangle : Shape
{
    private readonly double _width;
    private readonly double _height;

    public Rectangle(double width, double height, string colour) : base(colour)
    {

        _width = width;
        _height = height;
    }

    public override double Area()
    {
        return _width * _height;
    }
}

