using HW_T06_16_06_2026;
public class Trapezoid : Shape
{
    private double a;
    private double b;
    private double h;

    public Trapezoid(double a, double b, double h)
    {
        this.a = a;
        this.b = b;
        this.h = h;
    }

    public override double CalculateArea()
    {
        return 0.5 * (a + b) * h;
    }
}