public class Solution
{
    public int Search(int[] nums, int target)
    {
        int left = 0;
        int rigth = nums.Length - 1;

        while (left <= rigth)
        {
            int middle = (left + rigth) / 2;
            if (nums[middle] == target)
                return middle;
            else if (nums[middle] < target)
            {
                left = middle + 1;
            }
            else
            {
                rigth = middle - 1;
            }
        }

        return -1;
    }
}