namespace SortingAlgorithms
{
    public class BubbleSort : ISortAlgorithm
    {
        public SortingItem[] Sort(SortingItem[] items)
        {
            for (int i = 0; i < items.Length - 1; i++)
            {
                for (int j = 0; j < items.Length - i - 1; j++)
                {
                    if (items[j].Value > items[j + 1].Value)
                    {
                        SortHelper.Swap(items, j, j + 1);
                    }
                }
            }

            return items;
        }
    }
}
