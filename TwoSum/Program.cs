public class Solution {
    public int[] TwoSum(int[] nums, int target)
    {
        var dict = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++)
        {
            if (dict.ContainsKey(target - nums[i]))
                return new int[] { dict[target - nums[i]], i };
            dict[nums[i]] = i;
        }
        return new int[0];
    }
}

/* Самый хуевый способ
         var result = new int[2];
        
        for (var i = 0; i < nums.Length - 1; i++)
            for (var j = i + 1; j < nums.Length; j++)
            {
                if (nums[i] + nums[j] == target)
                {
                    result[0] = i;
                    result[1] = j;
                }
            }
        return result;

*/

internal class Program
{
    public static void Main(string[] args)
    {
        var sol = new Solution();
        var arr = new []{1,7,7,3,8};
        sol.TwoSum(arr, 15);
        Console.WriteLine(sol);
    }
}