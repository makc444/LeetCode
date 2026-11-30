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