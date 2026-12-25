// Source - https://stackoverflow.com/q/44506476
// Posted by Aiming for Moonshot, modified by community. See post 'Timeline' for change history
// Retrieved 2026-12-25, License - CC BY-SA 4.0

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Geometry
{
public class Geometry
{
    public double perimeter;
    public double area;
    public bool special;
}

public class Rect : Geometry
{
    public void Rectangle( double length, double width )
    {
        perimeter = (length + width) * 2;
        area = length * width;
        special = (length == width) ? true : false;

        Console.WriteLine("Rectangle information: ");
        Console.WriteLine("Perimeter: " + perimeter);
        Console.WriteLine("Area: " + area);
        if (special) Console.WriteLine("This is a special rectangle. In fact, this is a square!");
        Console.WriteLine();
    }
}

public class Cir : Geometry
{
    public void Circle(double radius)
    {
        perimeter = radius * 2 * Math.PI;
        area = radius * radius * Math.PI;

        Console.WriteLine("Perimeter: " + perimeter);
        Console.WriteLine("Area: " + area);
        Console.WriteLine();
    }
}

public class Main
{
    public static void main(String[] args)
    {
        Rectangle a = new Rectangle(23.00, 21.4);
        Circle b = new Circle(5.8);
    }
}
