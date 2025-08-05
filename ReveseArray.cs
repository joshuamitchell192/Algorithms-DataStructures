
using System.Reflection.Metadata;

public class ReverseArray
{
    public static int[] reverse(int[] arr)
    {
        int n = arr.Count();

        int[] resArr = new int[arr.Count()];

        for (int i = 0; i < n; i++)
        {
            resArr[i] = arr[n - 1 - i];
        }

        return resArr;
    }

    public static int[] reverseInPlace(int[] arr)
    {
        int n = arr.Length;

        for (int i = 0; i < n / 2; i++)
        {
            (arr[i], arr[n - 1 - i]) = (arr[n - 1 - i], arr[i]);
        }

        return arr;
    }
}