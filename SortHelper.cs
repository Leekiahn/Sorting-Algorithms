namespace SortingAlgorithms
{
    public static class SortHelper
    {
        public static void Swap<T>(T[] items, int i, int j)
        {
            var temp = items[i];
            items[i] = items[j];
            items[j] = temp;
        }
    }
}
