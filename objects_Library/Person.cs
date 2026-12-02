using System;

namespace Week2Lab;

public class Person : IComparable
{
    private int age;
    private string name;

    public Person(string name)
    {
        Name = name;
        age = 18;
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set { age = value; }
    }

    public int CompareTo(object obj)
    {
        if (obj == null)
        {
            return 1;
        }

        Person other = (Person)obj;
        return Name.CompareTo(other.Name);
    }
}
