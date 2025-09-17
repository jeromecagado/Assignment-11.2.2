namespace Assignment_11._2._2
{
    public class  LinkedNode 
    {
        public int val;
        public LinkedNode? next;

        public LinkedNode(int val)
        {
            this.val = val;
            this.next = null;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // builds list 1 -> 2 -> 3 -> 4 -> 5
            LinkedNode head = new LinkedNode(1);
            head.next = new LinkedNode(2);
            head.next.next = new LinkedNode(3);
            head.next.next.next = new LinkedNode(4);
            head.next.next.next.next = new LinkedNode(5);

            Console.Write("Original list: ");
            PrintList(head);
            Console.Write("Reversed list: ");
            PrintList(ReverseList(head));
        }

        static void PrintList(LinkedNode head)
        {
            LinkedNode current = head;
            while (current != null)
            {
                Console.Write(current.val + " ");
                current = current.next;
            }
            Console.WriteLine();
        }

        static LinkedNode ReverseList (LinkedNode head)
        {
            LinkedNode prev = null;
            LinkedNode curr = head;
            while (curr != null)
            {
                LinkedNode temp = curr.next;
                curr.next = prev;
                prev = curr;
                curr = temp;
            }
            return prev;
        }
    }
}
