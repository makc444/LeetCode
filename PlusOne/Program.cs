using System;
using System.Text;
using System.Linq;

public class Solution {
    public int[] PlusOne(int[] digits)
    {
        var num = new[] {0};
        var stringBuilder = new StringBuilder();
        if(digits.Length == 0)
        {
            return num;
        }

        foreach (var value in digits)
        {
            stringBuilder.Append(value);
        }
        int perem = int.Parse(stringBuilder.ToString());
        perem++;
        num = perem.ToString().Select(c => c - '0').ToArray();
        return num;
    }
}

internal class Program
{
    public static void Main(string[] args)
    {
        var num = new int[] { 1, 2, 4 };
        var plus = new Solution();
        var p = plus.PlusOne(num);
        foreach (var valiy in p)
        {
            Console.WriteLine(valiy);
        }
    }
}