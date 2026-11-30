internal class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine();
    }
}

public class Solution {
    public bool hasDuplicate(int[] nums)
    {
        if (nums.Length < 2)
            return false;
        var temp = new HashSet<int>();
            temp.Add(nums[0]);
        for (int i = 1; i < nums.Length; i++)
        {
            if (!temp.Add(nums[i]))
                return true;
        }
        
        return false;
    }
}

/*for (int i = 0; i < nums.Length -1 ; i++)
         {
             for (int j = i + 1; j < nums.Length; j++)
                 if (nums[i] == nums[j])
                 {
                     return true;
                 }
         }*/