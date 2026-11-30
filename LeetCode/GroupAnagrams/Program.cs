using System.Security.Cryptography.X509Certificates;

class Program
    {
    static void Main(string[] args)
    {
        Solution solution = new Solution();
        string[] strs = new string[] { "eat", "tea", "tan", "ate", "nat", "bat" };
        List<List<string>> result = (List<List<string>>)solution.GroupAnagrams(strs);
        foreach (var group in result)
        {
            Console.WriteLine("[" + string.Join(", ", group) + "]");
        }
    }
}