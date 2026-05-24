using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

// BenchmarkRunner.Run<SearchBenchmarks>();

[MemoryDiagnoser] // показывает сколько памяти используется
public class SearchBenchmarks
{
    private List<Driver> _drivers = new();
    private const int OrderX = 50;
    private const int OrderY = 50;

    [Params(1000, 10000, 100000)] // тестируем на разных объёмах данных
    public int DriverCount;

    [GlobalSetup] // выполняется один раз перед тестами
    public void Setup()
    {
        var rng = new Random(42); // 42 — фиксированный seed, чтобы данные были одинаковые
        _drivers = Enumerable.Range(0, DriverCount)
            .Select(i => new Driver(i, rng.Next(0, 100), rng.Next(0, 100)))
            .ToList();
    }

    [Benchmark]
    public List<Driver> Sort() =>
        DriverSearchAlgorithms.FindNearest_Sort(_drivers, OrderX, OrderY);

    [Benchmark]
    public List<Driver> PartialSort() =>
        DriverSearchAlgorithms.FindNearest_PartialSort(_drivers, OrderX, OrderY);

    [Benchmark]
    public List<Driver> MaxHeap() =>
        DriverSearchAlgorithms.FindNearest_MaxHeap(_drivers, OrderX, OrderY);
}