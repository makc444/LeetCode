public class Solution {
    public bool IsAnagram(string s, string t)
    {
        
    if (s.Length != t.Length) return false;

    var arr1 = new int[26];
    var arr2 = new int[26];

    for (int i = 0; i < s.Length; i++)
    {
        arr1[s[i]-'a']++;
        arr2[t[i]-'a']++;
    }

    for (int i = 0; i < 26; i++)
    {
        if (arr1[i] != arr2[i]) return false;
    }
    
    return true;
    }
}

internal class Program
{
    public static void Main(string[] args)
    {
        var t1 = new Solution();
        t1.IsAnagram("racecar", "carrace");
        Console.WriteLine("Hello World!");
    }
}

/*          Первое решение через SortedDictionary
if (s.Length != t.Length || s.Length == 0 || t.Length == 0)
    return false;

var hash1 = new SortedDictionary<char,int>();
var hash2 = new SortedDictionary<char,int>();
int count = 1;

for (int i = 0; i < s.Length; i++)
{
    if (!hash1.ContainsKey(s[i]))
        hash1.Add(s[i], count);
    else
        hash1[s[i]] = hash1.GetValueOrDefault(s[i]) + 1;
}

for (int i = 0; i < t.Length; i++)
{
     if (!hash2.ContainsKey(t[i]))
         hash2.Add(t[i], count);
     else
         hash2[t[i]] = hash2.GetValueOrDefault(t[i]) + 1;
}

foreach (var temp in hash1)
{
    if (!hash2.TryGetValue(temp.Key, out var value)||
        !EqualityComparer<int>.Default.Equals(value, temp.Value))
        return false;
}

return true;*/

/*          Второе решение через сортировку и сравнение строк
if (s.Length != t.Length)
return false;

var str1 = s.ToCharArray();
var str2 = t.ToCharArray();

Array.Sort(str1);
Array.Sort(str2);

for (int i = 0; i < str1.Length; i++)
{
if (str1[i] != str2[i])
    return false;
}

return true;*/