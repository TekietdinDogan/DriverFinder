using System;
using System.Collections.Generic;

// Создаём тестовых водителей
var drivers = new List<Driver>
{
    new Driver(1, 0, 0),
    new Driver(2, 5, 5),
    new Driver(3, 5, 6),
    new Driver(4, 6, 5),
    new Driver(5, 4, 5),
    new Driver(6, 5, 4),
    new Driver(7, 10, 10),
    new Driver(8, 9, 9),
};

// Заказ находится в точке (5, 5)
int orderX = 5, orderY = 5;

Console.WriteLine("=== Алгоритм 1: Sort ===");
var result1 = DriverSearchAlgorithms.FindNearest_Sort(drivers, orderX, orderY);
foreach (var d in result1)
    Console.WriteLine($"Водитель #{d.Id} — позиция ({d.X}, {d.Y})");

Console.WriteLine("\n=== Алгоритм 2: PartialSort ===");
var result2 = DriverSearchAlgorithms.FindNearest_PartialSort(drivers, orderX, orderY);
foreach (var d in result2)
    Console.WriteLine($"Водитель #{d.Id} — позиция ({d.X}, {d.Y})");

Console.WriteLine("\n=== Алгоритм 3: MaxHeap ===");
var result3 = DriverSearchAlgorithms.FindNearest_MaxHeap(drivers, orderX, orderY);
foreach (var d in result3)
    Console.WriteLine($"Водитель #{d.Id} — позиция ({d.X}, {d.Y})");

Console.WriteLine("\nГотово! Нажми любую клавишу...");
Console.ReadKey();