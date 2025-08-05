using System.Net.NetworkInformation;

public class RemoveIndex
{
    // hello, helo
    // [true] [true][true][true][false]
    public static bool[] computePrefix(string str1, string str2, int n)
    {
        bool[] prefix = new bool[n + 1];
        prefix[0] = true;

        // O(n)
        for (int i = 1; i < n + 1; i++)
        {
            prefix[i] = prefix[i - 1] && (str1[(i - 1)] == str2[(i - 1)]);
        }

        return prefix;
    }

    public static bool[] ComputeSuffix(string str1, string str2, int n, int m)
    {
        // ->
        // hello, helo
        // true && o == 0
        // true && l == l
        // true && l == e
        // [true] [true][true][false][false]

        bool[] suffix = new bool[n + 1];
        suffix[0] = true;

        for (int i = 1; i <= n; i++)
        {
            suffix[i] = suffix[i - 1] && (str1[m - i] == str2[n - i]);
        }

        return suffix;
    }

    public static List<int> RemoveIndicies(string str1, string str2)
    {
        int m = str1.Length;
        int n = str2.Length;
        if (m != n + 1)
        {
            return [-1];
        }

        // Time: O(n), Space: O(n)
        bool[] prefix = computePrefix(str1, str2, n);
        // Time: O(n), Space: O(n)
        bool[] suffix = ComputeSuffix(str1, str2, n, m);

        // Time: O(1), Space O(n)
        List<int> indicies = new List<int>();

        // Time: O(n)
        for (int i = 0; i <= n; i++)
        {
            // if (str1[0..i] == str2[0..i] && str1[(i+1)..m] == str2[i..n])
            // O(1)
            if (prefix[i] && suffix[n - i])
            {
                indicies.Add(i);
            }
        }

        return indicies.Count() == 0 ? [-1] : indicies;
    }
}