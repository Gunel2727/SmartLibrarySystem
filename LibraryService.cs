using System.Reflection;
using SmartLibrarySystem.Exceptions;

namespace SmartLibrarySystem;

public class LibraryService(Library library):ILibraryService
{
    public List<Book> GetAll()
    {
        return library.Books;
    }

    public Book Get(int id)
    {
        var existingBook= library.Books.FirstOrDefault(b => b.Id == id);
        if(existingBook == null)
            throw new BookNotFoundException($"Book with Id {id} not found ");
        return existingBook;
    }

    public void AddBook(Book book)
    {
        ValidateBook(book);
        var existingBook=library.Books.FirstOrDefault(b => b.Id == book.Id);
        if(existingBook != null)
            throw new BookAlreadyExistsException($"Book with Id {book.Id} already exists");
        library.Books.Add(book);
    }

    public void RemoveBook(int id)
    {
        var existingBook=library.Books.FirstOrDefault(b => b.Id == id);
        if(existingBook == null)
            throw new BookNotFoundException($"Book with Id {id} not found ");
        library.Books.Remove(existingBook);
    }

    public List<Book> FilterBooks(BookFilter filter)
    {
        var historyBooks = library.Books.Where(b => b.Category == BookCategory.History).ToList();
        return historyBooks;
    }

    private void ValidateBook(Book book)
    {
        var properties=typeof(Book).GetProperties();
        foreach (var prop in properties)
        {
            var minlengthAtrr = prop.GetCustomAttribute<MinLengthAttribute>();
            if (minlengthAtrr != null)
            {
                var value = prop.GetValue(book) as string;
                if (value == null || value.Length < minlengthAtrr.Length)
                {
                    throw new Exception($"{prop.Name} must be at least {minlengthAtrr.Length} characters long");
                }
            }
        }
        
    }
}