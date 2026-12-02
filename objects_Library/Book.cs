using System;

namespace Week2Lab;

public class Book : IComparable
{
    private string title;
    private Person author;

    public string Title
    {
        get { return title; }
        set { title = value; }
    }

    public Person Author
    {
        get { return author; }
        set { author = value; }
    }

    public Book(string title)
    {
        Title = title;
        Author = new Person("Unknown author");
    }

    public Book(Person author, string title)
    {
        Author = author;
        Title = title;
    }

    public int CompareTo(object obj)
    {
        if (obj == null)
        {
            return 1;
        }

        Book other = (Book)obj;
        return Title.CompareTo(other.Title);
    }

    public void GetSummary()
    {
        Console.WriteLine("Title: " + Title);
        Console.WriteLine("Author: " + Author.Name);
        Console.WriteLine("Author age: " + Author.Age);
    }
}
