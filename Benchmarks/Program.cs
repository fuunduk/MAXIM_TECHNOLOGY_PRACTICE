using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Core.Algorithms;
using Core.Models;

namespace Benchmarks;

public class DriverBenchmark
{
    private List<Driver> _drivers;
    private readonly Point _orderPos = new Point(250, 250);

    private readonly LinqDriverMatcher _linq = new();
    private readonly HeapDriverMatcher _heap = new();
    private readonly GridDriverMatcher _grid = new();

    [Params(1000, 10000)] // Тестируем на 1к и 10к водителей
    public int DriverCount;

    [GlobalSetup]
    public void Setup()
    {
        var rnd = new Random(42);
        _drivers = Enumerable.Range(0, DriverCount)
            .Select(i => new Driver(i, new Point(rnd.Next(0, 500), rnd.Next(0, 500))))
            .ToList();
    }

    [Benchmark]
    public void Linq() => _linq.FindClosestDrivers(_orderPos, _drivers, 5);

    [Benchmark]
    public void Heap() => _heap.FindClosestDrivers(_orderPos, _drivers, 5);

    [Benchmark]
    public void Grid() => _grid.FindClosestDrivers(_orderPos, _drivers, 5);
}

public class Program
{
    public static void Main(string[] args)
    {
        BenchmarkRunner.Run<DriverBenchmark>();
    }
}