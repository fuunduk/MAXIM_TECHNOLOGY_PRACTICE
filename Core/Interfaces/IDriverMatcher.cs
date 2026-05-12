using Core.Models;

namespace Core.Interfaces;

public interface IDriverMatcher
{
    IEnumerable<Driver> FindClosestDrivers(Point orderLocation, IEnumerable<Driver> drivers, int count = 5);
}