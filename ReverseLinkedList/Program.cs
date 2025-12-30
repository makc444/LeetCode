/*  Definition for singly-linked list.
Given the beginning of a singly linked list head, 
reverse the list, 
and return the new beginning of the list.

Example 1:

Input: head = [0,1,2,3]
,
Output: [3,2,1,0]
Example 2:

Input: head = []

Output: []
Constraints:

0 <= The length of the list <= 1000.
-1000 <= Node.val <= 1000
*/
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
    public ListNode ReverseList(ListNode head)
    {
        ListNode end = new ListNode();
        ListNode link = end;
        
        if (head == null)
            return end;
        

        while (head != null)
        {
            
        }
        
        return ListNode;
    }
}

internal class Program
{
    public static void Main(string[] args)
    {
        var list = new Solution();
        var list1 = new ListNode(0,
                        new ListNode(1, new ListNode(2, 
                            new ListNode(3, new ListNode(4)))));
        var list2 = new ListNode(0,
            new ListNode(1, new ListNode(2, 
                new ListNode(3, new ListNode(4)))));
        list.ReverseList(list1);
        list.ReverseList(list2);
        
        Console.WriteLine("Hello, World!");
    }
}