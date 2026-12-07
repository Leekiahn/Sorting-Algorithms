namespace SortingAlgorithms
{
    public class HeapSort : ISortAlgorithm
    {
        public SortingItem[] Sort(SortingItem[] items)
        {
            int n = items.Length;

            for (int i = n / 2 - 1; i >= 0; i--)
            {
                Heapify(items, n, i);
            }

            for (int i = n - 1; i > 0; i--)
            {
                SortHelper.Swap(items, 0, i);
                Heapify(items, i, 0);
            }

            return items;
        }

        private void Heapify(SortingItem[] items, int n, int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < n && items[left].Value > items[largest].Value)
            {
                largest = left;
            }

            if (right < n && items[right].Value > items[largest].Value)
            {
                largest = right;
            }

            if (largest != i)
            {
                SortHelper.Swap(items, i, largest);
                Heapify(items, n, largest);
            }
        }
    }
}