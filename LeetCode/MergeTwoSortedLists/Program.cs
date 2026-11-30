using System.Collections.Generic;

// Definition for singly-linked list.

internal class Program
{
    private static void Main(string[] args)
    {
        var list1 = new ListNode(1,
            new ListNode(2, new ListNode(5,
                new ListNode(6, new ListNode(7)))));
        var list2 = new ListNode(1,
            new ListNode(3, new ListNode(4,
                new ListNode(7, new ListNode(8)))));

        var sln = new Solution();
        sln.MergeTwoLists(list1, list2);
        Console.WriteLine(sln);
    }
}