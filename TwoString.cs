using System.Collections;

public class TwoString
{
    public static BitArray createStringBitArray(string s)
    {
        char[] uniqueChars = s.ToCharArray().ToHashSet().ToArray();
        BitArray uniqueCharBits = new BitArray(26, false);

        foreach (char c in s)
        {
            if (c >= 'a' && c <= 'z')
            {
                int index = c - 'a';
                uniqueCharBits[index] = true;
            }
        }

        return uniqueCharBits;
    }

    public static int convertToInt(BitArray array)
    {
        int res = 0;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i])
            {
                res |= (1 << i);
            }
        }

        return res;
    }

    public static string twoStrings(string s1, string s2)
    {
        // start with single letters and move to larger lengths of characters.
        // Return when there's a match
        // Max length will be the shortest string
        //

        string minString = (s1.Length <= s2.Length) ? s1 : s2;
        string maxString = (s1.Length >= s2.Length) ? s1 : s2;

        // O(n^2)
        // h, i
        // hi, ..
        // O(k)

        BitArray s1BitArray = createStringBitArray(s1);
        BitArray s2BitArray = createStringBitArray(s2);

        if (convertToInt(s1BitArray.And(s2BitArray)) > 0)
        {
            return "YES";
        }
        else
        {
            return "NO";
        }
    }
}