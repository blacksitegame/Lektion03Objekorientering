namespace Lektion03Objekorientering;

public class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double x, double y, double radius) : base(x, y)
    {
        Radius = radius;
    }

    public override double Area()
    {
        return Math.PI * Radius * Radius;
    }
}
