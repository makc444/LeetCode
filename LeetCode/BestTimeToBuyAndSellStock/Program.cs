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