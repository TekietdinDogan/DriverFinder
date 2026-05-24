using NUnit.Framework;

[TestFixture]
public class SearchTests
{
    private List<Driver> _drivers = new();

    [SetUp] // выполняется перед каждым тестом
    public void Setup()
    {
        // Создаём 10 водителей в известных позициях
        _drivers = new List<Driver>
        {
            new Driver(1, 0, 0),   // далеко от (5,5)
            new Driver(2, 5, 5),   // прямо на заказе!
            new Driver(3, 5, 6),   // рядом
            new Driver(4, 6, 5),   // рядом
            new Driver(5, 4, 5),   // рядом
            new Driver(6, 5, 4),   // рядом
            new Driver(7, 10, 10), // далеко
            new Driver(8, 9, 9),   // далеко
            new Driver(9, 0, 9),   // далеко
            new Driver(10, 9, 0),  // далеко
        };
    }

    // Тестим: алгоритм должен вернуть ровно 5 водителей
    [Test]
    public void Sort_Returns5Drivers()
    {
        var result = DriverSearchAlgorithms.FindNearest_Sort(_drivers, 5, 5);
        Assert.That(result.Count, Is.EqualTo(5));
    }

    // Тестим: самый близкий водитель должен быть первым (водитель 2 на позиции 5,5)
    [Test]
    public void Sort_ClosestDriverIsFirst()
    {
        var result = DriverSearchAlgorithms.FindNearest_Sort(_drivers, 5, 5);
        Assert.That(result[0].Id, Is.EqualTo(2));
    }

    // Те же тесты для других алгоритмов
    [Test]
    public void PartialSort_Returns5Drivers()
    {
        var result = DriverSearchAlgorithms.FindNearest_PartialSort(_drivers, 5, 5);
        Assert.That(result.Count, Is.EqualTo(5));
    }

    [Test]
    public void MaxHeap_Returns5Drivers()
    {
        var result = DriverSearchAlgorithms.FindNearest_MaxHeap(_drivers, 5, 5);
        Assert.That(result.Count, Is.EqualTo(5));
    }

    // Тестим: если водителей меньше 5 — вернуть сколько есть
    [Test]
    public void Sort_FewerThan5Drivers_ReturnsAll()
    {
        var few = _drivers.Take(3).ToList();
        var result = DriverSearchAlgorithms.FindNearest_Sort(few, 5, 5);
        Assert.That(result.Count, Is.EqualTo(3));
    }

    // Тестим: все три алгоритма дают одинаковый набор водителей
    [Test]
    public void AllAlgorithms_ReturnSameDrivers()
    {
        var r1 = DriverSearchAlgorithms.FindNearest_Sort(_drivers, 5, 5)
                    .Select(d => d.Id).OrderBy(x => x).ToList();
        var r2 = DriverSearchAlgorithms.FindNearest_PartialSort(_drivers, 5, 5)
                    .Select(d => d.Id).OrderBy(x => x).ToList();
        var r3 = DriverSearchAlgorithms.FindNearest_MaxHeap(_drivers, 5, 5)
                    .Select(d => d.Id).OrderBy(x => x).ToList();

        Assert.That(r1, Is.EqualTo(r2));
        Assert.That(r1, Is.EqualTo(r3));
    }
}