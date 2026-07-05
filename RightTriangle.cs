using HW_T06_16_06_2026;
public class RightTriangle : Shape
{
    private double baseSide;
    private double height;

    public RightTriangle(double baseSide, double height)
    {
        this.baseSide = baseSide;
        this.height = height;
    }

    public override double CalculateArea()
    {
        return 0.5 * baseSide * height;
    }
}