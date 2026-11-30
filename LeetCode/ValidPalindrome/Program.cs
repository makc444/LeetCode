using System.Text;

public class Solution {
    public bool IsPalindrome(string s)
    {
        if (s.Length < 2)
            return true;
        
        var st = new Stack<char>();
        int strLen = 0; 
        string str = s.ToLower();
        var sb = new StringBuilder();
        
        for (int i = 0; i < str.Length; i++)
        {
            if (str[i] >= 'a' && str[i] <= 'z' 
                || str[i]>= '0' && str[i] <= '9')
            {
                sb.Append(str[i]);
            }
        }

        str = sb.ToString();

        if (str.Length % 2 == 1)
        {
            strLen = (str.Length - 1) / 2;
        }
        else
        {
            strLen = str.Length / 2;
        }

        for (int i = 0; i < strLen; i++)
        {
            st.Push(str[i]);
        }
        if (str.Length %2 ==1)
        {
            for (int i = strLen + 1; i < str.Length; i++)
            {
                if (st.Peek() == str[i])
                {
                    st.Pop();
                }
                else
                {
                    return false;
                }
            }
        }
        else
        {
            for (int i = strLen; i < str.Length; i++)
            {
                if (st.Peek() == str[i])
                {
                    st.Pop();
                }
                else
                {
                    return false;
                }
            }
        }
        return true;
    }
}
internal class Program
{
    public static void Main(string[] args)
    {
        var per = new Solution();
        per.IsPalindrome("Was it a car or a cat I saw?");
        Console.WriteLine();
    }
}

/*      Быстро, но много кода
        if (s.Length < 2)
            return true;
        
        var st = new Stack<char>();
        int strLen = 0; 
        string[] sim = { " " , "?", "!", ".", ",","$","%","@","'", ":", ";", "#"
            ,"№","_","[","]","{","}","\"","|","-","\\","(",")","`"};
        string str = s.ToLower();
        
        for (int i = 0; i < sim.Length; i++)
        { 
            str = str.Replace(sim[i], "");
        }

        if (str.Length % 2 == 1)
        {
            strLen = (str.Length - 1) / 2;
        }
        else
        {
            strLen = str.Length / 2;
        }

        for (int i = 0; i < strLen; i++)
        {
            st.Push(str[i]);
        }
        if (str.Length %2 ==1)
        {
            for (int i = strLen + 1; i < str.Length; i++)
            {
                if (st.Peek() == str[i])
                {
                    st.Pop();
                }
                else
                {
                    return false;
                }
            }
        }
        else
        {
            for (int i = strLen; i < str.Length; i++)
            {
                if (st.Peek() == str[i])
                {
                    st.Pop();
                }
                else
                {
                    return false;
                }
            }
        }
        return true;
*/