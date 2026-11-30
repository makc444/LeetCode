using System.Text;

public class Solution
{
    public IList<IList<string>> GroupAnagrams(string[] strs)
    {
        if (strs == null || strs.Length == 0)
        {
            return new List<IList<string>>();
        }

        Dictionary<string, List<string>> anagram = new();

        foreach (var word in strs)
        {
            int[] sumvool = new int[26];

            foreach (char item in word)
            {
                sumvool[item - 'a']++;
            }

            StringBuilder sb = new();

            for (int i = 0; i < 26; i++)
            {
                sb.Append("#");
                sb.Append(sumvool[i]);
            }

            string key = sb.ToString();

            if (!anagram.ContainsKey(key))
            {
                anagram[key] = new List<string>();
            }

            anagram[key].Add(word);
        }

        return new List<IList<string>>(anagram.Values);
    }
}