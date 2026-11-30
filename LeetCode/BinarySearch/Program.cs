internal class Program
{
    public static void Main(string[] args)
    {
        var ekz = new Solution();
        var arr = new[] { -1, 0, 2, 4, 6, 8 };
        ekz.Search(arr, 3);
        Console.WriteLine(arr.Length);
        Console.WriteLine("Hello, World!");
    }
}