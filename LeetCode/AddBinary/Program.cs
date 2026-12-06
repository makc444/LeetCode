using System;
using System.Text;

public class Solution {
    public string AddBinary(string a, string b) {
        var firstStr = a.Length - 1;
        var secondStr = b.Length - 1;
        int rank = 0; // разряд, по которому идет счёт
        var res = new StringBuilder();
        while (firstStr >= 0 || secondStr >= 0 || rank > 0)
        {
            int sum = rank;
            if (firstStr >= 0)
            {
                sum += a[firstStr--] - '0';
            }

            if (secondStr >= 0)
            {
                sum += b[secondStr--] - '0';
            }
            res.Insert(0, (char)('0' + (sum % 2)));
            rank = sum / 2;
        }
        return res.ToString();
    }
}
internal class Program
{
    public static void Main(string[] args)
    {
        var instance = new Solution();
        var result = instance.AddBinary("101000","1011000");
        Console.WriteLine(result);
    }
}