namespace Week3LinkedList
{
    // A simple linked list that stores integers.
    public class LinkList
    {
        private Node head = null;

        public void AddToHead(int item)
        {
            Node newNode = new Node(item);
            newNode.Next = head;
            head = newNode;
        }

        public string DisplayItems()
        {
            Node temp = head;
            string buffer = "";

            while (temp != null)
            {
                buffer += temp.Data + " ";
                temp = temp.Next;
            }

            return buffer.TrimEnd();
        }

        public int NumberOfItems()
        {
            Node temp = head;
            int count = 0;

            while (temp != null)
            {
                count++;
                temp = temp.Next;
            }

            return count;
        }

        public bool IsPresent(int item)
        {
            Node temp = head;

            while (temp != null)
            {
                if (temp.Data == item)
                {
                    return true;
                }

                temp = temp.Next;
            }

            return false;
        }

        // Rearranges the existing nodes so values below x come first.
        // The relative order within each partition is preserved.
        public void PartitionAround(int x)
        {
            Node lessHead = null;
            Node lessTail = null;
            Node greaterOrEqualHead = null;
            Node greaterOrEqualTail = null;
            Node current = head;

            while (current != null)
            {
                Node nextNode = current.Next;
                current.Next = null;

                if (current.Data < x)
                {
                    if (lessHead == null)
                    {
                        lessHead = current;
                        lessTail = current;
                    }
                    else
                    {
                        lessTail.Next = current;
                        lessTail = current;
                    }
                }
                else
                {
                    if (greaterOrEqualHead == null)
                    {
                        greaterOrEqualHead = current;
                        greaterOrEqualTail = current;
                    }
                    else
                    {
                        greaterOrEqualTail.Next = current;
                        greaterOrEqualTail = current;
                    }
                }

                current = nextNode;
            }

            if (lessHead == null)
            {
                head = greaterOrEqualHead;
            }
            else
            {
                lessTail.Next = greaterOrEqualHead;
                head = lessHead;
            }
        }
    }
}
