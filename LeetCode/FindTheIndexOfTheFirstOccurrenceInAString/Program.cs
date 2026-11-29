using System;

public class Solution {
    public int StrStr(string haystack, string needle)
    {
        for (int i = 0; i < haystack.Length - 1; i++)
        {
            if (haystack[i] == needle[0])
            {
                
            }
        }
        return -1;
    }
}

internal class Program
{
    public static void Main(string[] args)
    {
        var plus = new Solution();
        Console.WriteLine(plus.StrStr("abc", "def"));
    }
}