namespace Week3LinkedList
{
    // A node stores one integer and a reference to the next node.
    public class Node
    {
        private int data;
        private Node next;

        public Node(int item)
        {
            Data = item;
            Next = null;
        }

        public int Data
        {
            get { return data; }
            set { data = value; }
        }

        public Node Next
        {
            get { return next; }
            set { next = value; }
        }
    }
}
