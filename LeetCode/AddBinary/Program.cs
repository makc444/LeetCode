using System;
public class Solution {
    public string AddBinary(string a, string b) {
        var firstStr = a.Length - 1;
        var secondStr = b.Length - 1;
        var result = "";
        var res = "";
        if (firstStr >= secondStr)
        {
            result = a;
        }
        else
        {
            result = b + 1;
        }
        for (int i = result.Length - 1; i >= 0; i--)
        {
            if (a[i] == '0' || b[i] == '0')
            {
                res = result.Insert(i, "1");
            }
            
        }
        return res;
    }
}
internal class Program
{
    public static void Main(string[] args)
    {
        var instance = new Solution();
        var result = instance.AddBinary("1010","1011");
        Console.WriteLine(result);
    }
}