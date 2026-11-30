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