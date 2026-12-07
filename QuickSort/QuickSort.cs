namespace SortingAlgorithms
{
    public class QuickSort : ISortAlgorithm
    {
        public SortingItem[] Sort(SortingItem[] items)
        {
            QuickSortRecursive(items, 0, items.Length - 1);
            return items;
        }

        private void QuickSortRecursive(SortingItem[] items, int low, int high)
        {
            if (low < high)
            {
                int pivotIndex = Partition(items, low, high);
                QuickSortRecursive(items, low, pivotIndex - 1);
                QuickSortRecursive(items, pivotIndex + 1, high);
            }
        }

        private int Partition(SortingItem[] items, int low, int high)
        {
            var pivot = items[high];
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                if (items[j].Value <= pivot.Value)
                {
                    i++;
                    SortHelper.Swap(items, i, j);
                }
            }
            SortHelper.Swap(items, i + 1, high);
            return i + 1;
        }
    }
}