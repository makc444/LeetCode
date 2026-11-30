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

internal class Program
{
    public static void Main(string[] args)
    {
        var ekz = new Solution();
        var arr = new[] { -1, 0, 2, 4, 6, 8 };
        ekz.Search(arr, 3);
        Console.WriteLine(arr.Length);
        Console.WriteLine("Hello, World!");
    }
}