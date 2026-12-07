namespace SortingAlgorithms
{
    public class SelectionSort : ISortAlgorithm
    {
        public SortingItem[] Sort(SortingItem[] items)
        {
            for (int i = 0; i < items.Length - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < items.Length; j++)
                {
                    if (items[j].Value < items[minIndex].Value)
                    {
                        minIndex = j;
                    }
                }

                if (minIndex != i)
                {
                    SortHelper.Swap(items, i, minIndex);
                }
            }

            return items;
        }
    }
}