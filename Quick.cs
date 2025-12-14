using System;

namespace QuickSort
{
    public class Quick
    {
        public delegate bool Comparison(object a, object b);

        public static void Sort(object[] array, int left, int right, Comparison cmp)
        {
            if (left >= right) return;

            int pivotIndex = Partition(array, left, right, cmp);
            Sort(array, left, pivotIndex - 1, cmp);
            Sort(array, pivotIndex + 1, right, cmp);
        }


        public static int Partition(object[] array, int left, int right, Comparison cmp)
        {
            int i = left;
            object pivot = array[i];

            for (int j = i + 1; j <= right; j++)
            {
                if (!cmp(array[j], pivot))
                {
                    i++;
                    Swap(array, i, j);
                }
            }

            Swap(array, left, i);
            return i;
        }

        public static void Swap(object[] array, int first, int second)
        {
            object temp = array[first];
            array[first] = array[second];
            array[second] = temp;
        }
    }
}
