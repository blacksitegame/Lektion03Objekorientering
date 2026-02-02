namespace Lektion03Objekorientering;

public abstract class Shape
{
    public double X { get; set; }
    public double Y { get; set; }

    public Shape(double x, double y)
    {
        X = x;
        Y = y;
    }

    public Shape() : this(1, 1)
    {
    }

    public abstract double Area();
}
