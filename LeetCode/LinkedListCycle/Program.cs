using System;

// Definition for singly-linked list.
public class ListNode {
    public int val;
    public ListNode next;
    public ListNode(int x) {
        val = x;
        next = null;
    }
}

public class Solution
{
    public bool HasCycle(ListNode head)
    {
        return true;
    }
}

internal class Program
{
    public static void Main(string[] args)
    {
        var instance = new Solution();
        var linkedList = new ListNode(1);
        linkedList.next = new ListNode(-1);
        linkedList.next.next = new ListNode(5);
        linkedList.next.next.next = new ListNode(3);
        var result = instance.HasCycle(linkedList);
        Console.WriteLine(result);
    }
}