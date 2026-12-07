using System.Diagnostics;
using SortingAlgorithms;

class Program
{
    private const int ITEM_COUNT = 1000;
    private const int MAX_VALUE = 10000;
    private const int PREVIEW_COUNT = 10;

    static void Main(string[] args)
    {
        var originalItems = CreateRandomItems(ITEM_COUNT, MAX_VALUE);

        RunSortTest("버블 정렬", new BubbleSort(), originalItems.ToArray());
        RunSortTest("선택 정렬", new SelectionSort(), originalItems.ToArray());
        RunSortTest("삽입 정렬", new InsertionSort(), originalItems.ToArray());
        RunSortTest("퀵 정렬", new QuickSort(), originalItems.ToArray());
        RunSortTest("병합 정렬", new MergeSort(), originalItems.ToArray());
        RunSortTest("힙 정렬", new HeapSort(), originalItems.ToArray());
    }

    private static void RunSortTest(string displayName, ISortAlgorithm sortAlgorithm, SortingItem[] items)
    {
        Console.WriteLine($"{displayName} 알고리즘: {sortAlgorithm.GetType().Name} -------------------------------");
        Console.WriteLine($"[정렬 전] {FormatPreview(items)}");

        // 병합 정렬처럼 원본을 수정하지 않고 새 배열을 반환하는 알고리즘도 있으므로, 반환값으로 결과를 확인한다.
        var stopwatch = Stopwatch.StartNew();
        var sortedItems = sortAlgorithm.Sort(items);
        stopwatch.Stop();

        Console.WriteLine($"[정렬 후] {FormatPreview(sortedItems)}");
        Console.WriteLine($"개수: {sortedItems.Length}");
        Console.WriteLine($"정렬 확인: {(IsSortedAscending(sortedItems) ? "성공" : "실패")}");
        Console.WriteLine($"소요 시간: {stopwatch.Elapsed.TotalMilliseconds:F3} ms");
        Console.WriteLine();
    }

    private static SortingItem[] CreateRandomItems(int count, int maxValue)
    {
        var items = new SortingItem[count];

        for (int i = 0; i < count; i++)
        {
            items[i] = new SortingItem(Random.Shared.Next(maxValue));
        }

        return items;
    }

    private static bool IsSortedAscending(SortingItem[] items)
    {
        for (int i = 0; i < items.Length - 1; i++)
        {
            if (items[i].Value > items[i + 1].Value)
            {
                return false;
            }
        }

        return true;
    }

    private static string FormatPreview(SortingItem[] items)
    {
        var head = items.Take(PREVIEW_COUNT).Select(item => item.Value);
        var tail = items.TakeLast(PREVIEW_COUNT).Select(item => item.Value);

        return $"{string.Join(", ", head)} ... {string.Join(", ", tail)}";
    }
}
