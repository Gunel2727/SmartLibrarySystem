namespace SmartLibrarySystem;

public interface ILibraryService
{
    List<Book> GetAll();
    Book Get(int id);
    void AddBook(Book book);
    void RemoveBook(int id);
    List<Book> FilterBooks(BookFilter filter);    
}