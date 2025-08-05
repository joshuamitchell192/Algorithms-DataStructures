

public class MaxSubArray
{
    public static int FindMax(int[] arr, int k)
    {
        // Calculate the first window
        // Init the max
        // Move the window and update the sum

        int n = arr.Length;
        int maxSum = arr[0..k].Sum();

        // [][][][]
        for (int i = 1; i <= n - k; i++)
        {
            int windowSum = arr[i..(i + k)].Sum();
            if (windowSum > maxSum)
            {
                maxSum = windowSum;
            }
        }

        return maxSum;

    }
}