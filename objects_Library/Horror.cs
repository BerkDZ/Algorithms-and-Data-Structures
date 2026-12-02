namespace Week2Lab;

public class Horror : Book
{
    public Horror(string title) : base(title)
    {
        Author = new Person("Stephen King");
    }
}
