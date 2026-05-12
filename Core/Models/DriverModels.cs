namespace Core.Models;

public record Point(int X, int Y);

public record Driver(int Id, Point Location);

public static class DistanceHelper
{
    public static double GetDistanceSq(Point p1, Point p2)
    {
        double dx = p1.X - p2.X;
        double dy = p1.Y - p2.Y;
        return dx * dx + dy * dy;
    }
}