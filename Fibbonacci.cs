
public class Fibbonacci
{
    public static List<Int128> createSequence(int n)
    {
        List<Int128> fibbonacci = new List<Int128>() { 0, 1 };

        int i = 2;

        while (fibbonacci.Count() < n)
        {
            fibbonacci.Add(fibbonacci[i - 2] + fibbonacci[i - 1]);
            i++;
        }

        return fibbonacci;
    }
}