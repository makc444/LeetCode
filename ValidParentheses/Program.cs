public class Solution {
    public bool IsValid(string s)
    {
        if (s.Length < 2 || s.Length % 2 != 0)
        {
            return false;
        }
        
        var stack = new Stack<char>();
        
        if (!((s[0] == ')') ||(s[0] == ']') ||(s[0] == '}')))
            stack.Push(s[0]);
        else 
            return false;
        
        for (int i = 1; i < s.Length; i++)
        {
            if (stack.Count != 0)
            {
                if ((stack.Peek() == '(' && s[i] == ')')
                    || (stack.Peek() == '[' && s[i] == ']')
                    || (stack.Peek() == '{' && s[i] == '}'))
                {
                    stack.Pop();
                }
                else
                {
                    stack.Push(s[i]);
                }
            }
            else
            {
                stack.Push(s[i]);
            }
        }

        if (stack.Count > 1)
            return false;
        
        return true;
    }
}

internal class Program
{
    public static void Main(string[] args)
    {
        var ekz = new Solution();
        ekz.IsValid("()[]{}");
        Console.WriteLine("Hello, World!");
    }
}