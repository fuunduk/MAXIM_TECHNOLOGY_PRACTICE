using Core.Interfaces;
using Core.Models;

namespace Core.Algorithms;

public class HeapDriverMatcher : IDriverMatcher
{
    public IEnumerable<Driver> FindClosestDrivers(Point orderLocation, IEnumerable<Driver> drivers, int count = 5)
    {
        var pq = new PriorityQueue<Driver, double>();

        foreach (var driver in drivers)
        {
            pq.Enqueue(driver, DistanceHelper.GetDistanceSq(driver.Location, orderLocation));
        }

        var result = new List<Driver>();
        while (result.Count < count && pq.Count > 0)
        {
            result.Add(pq.Dequeue());
        }
        return result;
    }
}