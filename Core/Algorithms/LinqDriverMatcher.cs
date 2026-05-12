using Core.Interfaces;
using Core.Models;

namespace Core.Algorithms;

public class LinqDriverMatcher : IDriverMatcher
{
    public IEnumerable<Driver> FindClosestDrivers(Point orderLocation, IEnumerable<Driver> drivers, int count = 5)
    {
        return drivers
            .OrderBy(d => DistanceHelper.GetDistanceSq(d.Location, orderLocation))
            .Take(count);
    }
}