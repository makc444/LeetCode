using System;
public class Solution {
    public string AddBinary(string a, string b) {
        return a + b;
    }
}
internal class Program
{
    public static void Main(string[] args)
    {
        var instance = new Solution();
        var result = instance.AddBinary("ab","bc");
        Console.WriteLine(result);
    }
}