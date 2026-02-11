namespace SmartLibrarySystem.Exceptions;

public class IndexOutOfRangeException:Exception
{
    public IndexOutOfRangeException()
    {
    }
    public IndexOutOfRangeException(string message) : base(message)
    {
    }

    public IndexOutOfRangeException(string message, Exception inner) : base(message, inner)
    {
        
    }
}