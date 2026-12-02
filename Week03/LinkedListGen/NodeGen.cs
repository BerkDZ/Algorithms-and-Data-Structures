using System;

namespace LinkedListGen
{
    // A generic node. T must implement IComparable so values can be compared.
    public class NodeGen<T> : IComparable where T : IComparable
    {
        private T data;
        private NodeGen<T> next;

        public T Data
        {
            get { return data; }
            set { data = value; }
        }

        public NodeGen<T> Next
        {
            get { return next; }
            set { next = value; }
        }

        public NodeGen(T item)
        {
            Data = item;
            Next = null;
        }

        public int CompareTo(object obj)
        {
            T other = (T)obj;
            return Data.CompareTo(other);
        }
    }
}
