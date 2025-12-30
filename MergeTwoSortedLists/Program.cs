using System.Collections.Generic;

// Definition for singly-linked list.
public class ListNode
{
    public int val;
    public ListNode next;

    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}

public class Solution
{
    public ListNode MergeTwoLists(ListNode list1, ListNode list2)
    {
        ListNode mergedHead = new ListNode(0);
        ListNode link = mergedHead;

        while (list1 != null && list2 != null)
        {
            if (list1.val >= list2.val)
            {
                link.next = list2;
                list2 = list2.next;
            }
            else
            {
                link.next = list1;
                list1 = list1.next;
            }

            link = link.next;
        }

        if (list1 == null)
        {
            link.next = list2;
        }
        else
        {
            link.next = list1;
        }

        return mergedHead.next;
    }
}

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