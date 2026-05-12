using Core.Interfaces;
using Core.Models;

namespace Core.Algorithms;

public class GridDriverMatcher : IDriverMatcher
{
    public IEnumerable<Driver> FindClosestDrivers(Point orderLocation, IEnumerable<Driver> drivers, int count = 5)
    {
        return drivers
            .Where(d => Math.Abs(d.Location.X - orderLocation.X) <= 100 &&
                        Math.Abs(d.Location.Y - orderLocation.Y) <= 100)
            .OrderBy(d => DistanceHelper.GetDistanceSq(d.Location, orderLocation))
            .Take(count);
    }
}