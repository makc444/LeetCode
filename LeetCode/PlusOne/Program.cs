using System;

internal class Program
{
    public static void Main(string[] args)
    {
        var num = new int[] { 9, 9, 9};
        var plus = new Solution();
        var p = plus.PlusOne(num);
        foreach (var value in p)
        {
            Console.WriteLine(value);
        }
    }
}