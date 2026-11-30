using System;

public class Solution {
    public int MySqrt(int x)
    {
        // Мое решение
        /*int num = 0;
        uint next = 1;
        decimal result1 = num * num;
        decimal result2 = next * next;
        while (!(result1 <= x && result2 > x))
        {
            result1 = num * num;
            result2 = next * next;
            if (result1 <= x & result2 > x)
            {
                return num;
            }
            num++;
            next++;
        }
        return 0;*/
        
        return 0;
    }
}

internal class Program
{
    public static void Main(string[] args)
    {
        var plus = new Solution();
        var num = plus.MySqrt(2147395600);
        Console.WriteLine(num);
    }
}