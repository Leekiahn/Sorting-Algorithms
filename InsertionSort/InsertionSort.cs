namespace SortingAlgorithms
{
    public class InsertionSort : ISortAlgorithm
    {
        public SortingItem[] Sort(SortingItem[] items)
        {
            for (int i = 1; i < items.Length; i++)
            {
                var key = items[i];
                int j = i - 1;
                while (j >= 0 && items[j].Value > key.Value)
                {
                    items[j + 1] = items[j];
                    j--;
                }

                items[j + 1] = key;
            }

            return items;
        }
    }
}