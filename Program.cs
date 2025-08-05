using System;

class Program
{
    static void Main(string[] args)
    {
        switch (args[0])
        {
            case "remove":
                List<int> res = RemoveIndex.RemoveIndicies(args[1], args[2]);
                foreach (int item in res)
                {
                    Console.Write($"{item} ");
                }
                break;
            case "maxSub":
                int[] inputArray = [.. args[1].ToCharArray().Select((v) => (int)char.GetNumericValue(v))];
                int windowSize = Convert.ToInt32(args[2]);
                int maxSum = MaxSubArray.FindMax(inputArray, windowSize);

                Console.WriteLine($"Max: {maxSum}");
                break;

            case "reverse":
                int[] inputArr = [.. args[1].ToCharArray().Select((v) => (int)char.GetNumericValue(v))];
                int[] resultArr = ReverseArray.reverse(inputArr);

                for (int i = 0; i < resultArr.Count(); i++)
                {
                    Console.Write($"{resultArr[i]} ");
                }
                break;

            case "reverse-in-place":
                int[] revInPlaceinputArr = [.. args[1].ToCharArray().Select((v) => (int)char.GetNumericValue(v))];
                int[] revInPlaceResult = ReverseArray.reverseInPlace(revInPlaceinputArr);

                for (int i = 0; i < revInPlaceResult.Count(); i++)
                {
                    Console.Write($"{revInPlaceResult[i]} ");
                }
                break;

            case "fibbonacci":
                int fibbInput = Convert.ToInt32(args[1]);

                List<Int128> fibbRes = Fibbonacci.createSequence(fibbInput);

                for (int i = 0; i < fibbRes.Count; i++)
                {
                    Console.Write($"{fibbRes[i]} ");
                }

                break;
        }
    }
}