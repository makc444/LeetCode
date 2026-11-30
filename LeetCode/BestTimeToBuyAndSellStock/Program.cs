public class Solution
{
    public int MaxProfit(int[] prices)
    {
        int result = 0;
        int minElement = prices[0];
        int raznicha = 0;

        for (int i = 1; i < prices.Length; i++)
        {
            if (minElement >= prices[i])
            {
                minElement = prices[i];
            }

            if (minElement < prices[i])
            {
                raznicha = prices[i] - minElement;
            }

            if (result < raznicha)
            {
                result = raznicha;
            }
        }

        Console.WriteLine($"{result}");

        return result;
    }
}

internal class Program
{
    public static void Main(string[] args)
    {
        var arr1 = new[] { 1, 4, 2 };
        var arr2 = new[] { 3, 2, 6, 5, 0, 3 };
        var first = new Solution();
        first.MaxProfit(arr1);
        first.MaxProfit(arr2);
        Console.WriteLine("Hello, World!");
    }
}