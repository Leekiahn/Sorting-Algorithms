namespace SortingAlgorithms
{
    public class MergeSort : ISortAlgorithm
    {
        public SortingItem[] Sort(SortingItem[] items)
        {
            if (items.Length <= 1)
            {
                return items;
            }

            return MergeSortRecursive(items);
        }

        private SortingItem[] MergeSortRecursive(SortingItem[] items)
        {
            if (items.Length <= 1)
            {
                return items;
            }

            int mid = items.Length / 2;
            var left = new SortingItem[mid];
            var right = new SortingItem[items.Length - mid];
            Array.Copy(items, 0, left, 0, mid);
            Array.Copy(items, mid, right, 0, items.Length - mid);

            left = MergeSortRecursive(left);
            right = MergeSortRecursive(right);

            return Merge(left, right);
        }

        private SortingItem[] Merge(SortingItem[] left, SortingItem[] right)
        {
            var result = new SortingItem[left.Length + right.Length];
            int i = 0, j = 0, k = 0;
            while (i < left.Length && j < right.Length)
            {
                if (left[i].Value <= right[j].Value)
                {
                    result[k++] = left[i++];
                }
                else
                {
                    result[k++] = right[j++];
                }
            }
            
            while (i < left.Length)
            {
                result[k++] = left[i++];
            }

            while (j < right.Length)
            {
                result[k++] = right[j++];
            }

            return result;
        }
    }
}