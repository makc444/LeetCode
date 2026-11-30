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