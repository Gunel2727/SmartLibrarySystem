namespace SmartLibrarySystem;
public delegate bool BookFilter(Book book);
public class Library
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Address {get;set;}
    public List<Book> Books { get; set; } = new List<Book>();

    public Book this[int index]
    {
        get
        {
            if(index>=0 && index<Books.Count)
                return Books[index];
            throw new IndexOutOfRangeException($"Index {index} is out of range");
        }
        set
        {
            if(index >= 0 && index < Books.Count)
                Books[index] = value;
        }
    }
}