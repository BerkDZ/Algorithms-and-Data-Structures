using System;

namespace LinkedListGen
{
    // A generic linked list that can store values such as int and string.
    public class LinkListGen<T> where T : IComparable
    {
        private NodeGen<T> head;

        public LinkListGen()
        {
            head = null;
        }

        public void AddToHead(T item)
        {
            NodeGen<T> newNode = new NodeGen<T>(item);
            newNode.Next = head;
            head = newNode;
        }

        public string DisplayList()
        {
            NodeGen<T> temp = head;
            string buffer = "";

            while (temp != null)
            {
                buffer += temp.Data.ToString() + " ";
                temp = temp.Next;
            }

            return buffer.TrimEnd();
        }

        // Alias included because the worksheet also calls this DisplayItems.
        public string DisplayItems()
        {
            return DisplayList();
        }

        public int NumberOfItems()
        {
            NodeGen<T> temp = head;
            int count = 0;

            while (temp != null)
            {
                count++;
                temp = temp.Next;
            }

            return count;
        }

        public bool IsPresentItem(T item)
        {
            NodeGen<T> temp = head;

            while (temp != null)
            {
                if (temp.Data.CompareTo(item) == 0)
                {
                    return true;
                }

                temp = temp.Next;
            }

            return false;
        }

        // Alias included for consistency with the non-generic list exercise.
        public bool IsPresent(T item)
        {
            return IsPresentItem(item);
        }

        public void AppendItem(T item)
        {
            NodeGen<T> newNode = new NodeGen<T>(item);

            if (head == null)
            {
                head = newNode;
                return;
            }

            NodeGen<T> temp = head;
            while (temp.Next != null)
            {
                temp = temp.Next;
            }

            temp.Next = newNode;
        }

        // Removes every node whose value matches item. Returns true if anything was removed.
        public bool RemoveItem(T item)
        {
            bool removed = false;

            // First remove matching nodes at the head of the list.
            while (head != null && head.Data.CompareTo(item) == 0)
            {
                head = head.Next;
                removed = true;
            }

            NodeGen<T> previous = head;
            NodeGen<T> current = head;

            while (current != null)
            {
                if (current.Data.CompareTo(item) == 0)
                {
                    previous.Next = current.Next;
                    current = current.Next;
                    removed = true;
                }
                else
                {
                    previous = current;
                    current = current.Next;
                }
            }

            return removed;
        }

        // Inserts item into a list that is already in ascending order.
        public void InsertInOrder(T item)
        {
            NodeGen<T> newNode = new NodeGen<T>(item);

            if (head == null || item.CompareTo(head.Data) <= 0)
            {
                newNode.Next = head;
                head = newNode;
                return;
            }

            NodeGen<T> temp = head;
            while (temp.Next != null && item.CompareTo(temp.Next.Data) > 0)
            {
                temp = temp.Next;
            }

            newNode.Next = temp.Next;
            temp.Next = newNode;
        }
    }
}
