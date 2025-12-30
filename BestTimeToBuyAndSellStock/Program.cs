public class Solution
{
    public int MaxProfit(int[] prices)
    {
        int minIndex = 0;

        int minElement = prices[0];

        for (int i = 1; i < prices.Length - 1; i++)
        {
            if (minElement >= prices[i])
            {
                minElement = prices[i];
                minIndex = i;
            }
        }

        int maxElement = minElement;

        for (int i = minIndex; i < prices.Length; i++)
        {
            if (maxElement < prices[i])
                maxElement = prices[i];
        }

        return maxElement - minElement;
    }
}

internal class Program
{
    public static void Main(string[] args)
    {
        var arr = new[] { 1,4,2 };
        var first = new Solution();
        first.MaxProfit(arr);
        Console.WriteLine("Hello, World!");
    }
}