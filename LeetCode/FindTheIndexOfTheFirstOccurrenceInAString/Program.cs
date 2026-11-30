using System;

public class Solution {
    public int StrStr(string haystack, string needle)
    {
        /* 1-е решение
         if (string.IsNullOrEmpty(needle) ||  string.IsNullOrEmpty(haystack))
        {
            return -1;
        }
        
        if (haystack.Contains(needle))
        {
            return 0;
        }
        return -1;*/
        // 2-е решение
        return haystack.IndexOf(needle);
    }
}

internal class Program
{
    public static void Main(string[] args)
    {
        var plus = new Solution();
        Console.WriteLine(plus.StrStr("abcde", "def"));
    }
}