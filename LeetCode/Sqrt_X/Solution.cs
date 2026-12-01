public class Solution {
    public int MySqrt(int x)
    {
        // Мое решение
        /*int num = 0;
        uint next = 1;
        decimal result1 = num * num;
        decimal result2 = next * next;
        while (!(result1 <= x && result2 > x))
        {
            result1 = num * num;
            result2 = next * next;
            if (result1 <= x & result2 > x)
            {
                return num;
            }
            num++;
            next++;
        }
        return 0;*/
        // Быстрое решение
        if (x < 2)
        {
            return x;
        }
        long low = 1, high = x/2;
        while (low <= high)
        {
            long middle = low + (high - low) / 2;
            if (middle*middle <= x)
            {
                low = middle + 1;
            }
            else
            {
                high = middle - 1;
            }
        }
        return (int)high;
    }
}