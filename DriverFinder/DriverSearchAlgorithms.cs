public static class DriverSearchAlgorithms
{
    // Алгоритм 1: Сортировка всего списка (самое простое)
    // Считаем расстояние до каждого водителя, сортируем, берём первые 5
    public static List<Driver> FindNearest_Sort(List<Driver> drivers, int orderX, int orderY)
    {
        return drivers
            .OrderBy(d => Distance(d, orderX, orderY))
            .Take(5)
            .ToList();
    }

    // Алгоритм 2: Частичная сортировка через MinHeap (быстрее на больших данных)
    // Не сортируем весь список — просто ищем минимум 5 раз
    public static List<Driver> FindNearest_PartialSort(List<Driver> drivers, int orderX, int orderY)
    {
        var pq = new PriorityQueue<Driver, double>();

        foreach (var driver in drivers)
        {
            pq.Enqueue(driver, Distance(driver, orderX, orderY));
        }

        var result = new List<Driver>();
        for (int i = 0; i < 5 && pq.Count > 0; i++)
        {
            result.Add(pq.Dequeue());
        }
        return result;
    }

    // алгоритм 3: макс-куча размером 5 (лучший для потоков данных)
    // Держим "корзину" из 5 ближайших, заменяем если нашли ближе
    public static List<Driver> FindNearest_MaxHeap(List<Driver> drivers, int orderX, int orderY)
    {
        // Используем PriorityQueue с отрицательным расстоянием — имитирует макс-кучу
        // Отрицательное потому что PriorityQueue всегда достаёт НАИМЕНЬШИЙ элемент
        // -dist: самое большое расстояние = самое отрицательное = достаётся первым
        var heap = new PriorityQueue<Driver, double>();

        foreach (var driver in drivers)
        {
            double dist = Distance(driver, orderX, orderY);
            heap.Enqueue(driver, -dist); // минус = макс-куча

            // Если набралось больше 5 — выкидываем самого ДАЛЬНЕГО
            if (heap.Count > 5)
                heap.Dequeue();
        }

        // В куче остались 5 ближайших
        return heap.UnorderedItems.Select(x => x.Element).ToList();
    }

    // Вспомогательный метод: Евклидово расстояние
    private static double Distance(Driver d, int x, int y)
    {
        int dx = d.X - x;
        int dy = d.Y - y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}