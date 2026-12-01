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
        /*while (firstStr > 0 || secondStr > 0)
        {
            if ((a[firstStr] == 1 && b[secondStr] == 0) || (a[firstStr] == 0 && b[secondStr] == 1))
            {
                result[firstStr] = "1";
            }
            firstStr--;
            secondStr--;
        }*/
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