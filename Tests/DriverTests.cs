using Core.Algorithms;
using Core.Interfaces;
using Core.Models;
using NUnit.Framework;

namespace Tests;

[TestFixture]
public class DriverTests
{
    private List<Driver> _testDrivers;

    [SetUp]
    public void Setup()
    {
        _testDrivers = new List<Driver>
        {
            new Driver(1, new Point(10, 10)),
            new Driver(2, new Point(1, 1)),   // Самый близкий к 0,0
            new Driver(3, new Point(5, 5)),
            new Driver(4, new Point(100, 100)),
            new Driver(5, new Point(2, 2)),   // Второй по близости
            new Driver(6, new Point(0, 5))
        };
    }

    // Этот тест запустится 3 раза (для каждого алгоритма)
    [Test]
    [TestCase(typeof(LinqDriverMatcher))]
    [TestCase(typeof(HeapDriverMatcher))]
    [TestCase(typeof(GridDriverMatcher))]
    public void FindClosestDrivers_ShouldReturnCorrectOrder(Type matcherType)
    {
        var matcher = (IDriverMatcher)Activator.CreateInstance(matcherType)!;
        var orderLoc = new Point(0, 0);

        var result = matcher.FindClosestDrivers(orderLoc, _testDrivers, 2).ToList();

        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result[0].Id, Is.EqualTo(2)); // (1,1) ближе всего
        Assert.That(result[1].Id, Is.EqualTo(5)); // (2,2) второй
    }
}