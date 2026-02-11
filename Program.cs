using SmartLibrarySystem.Exceptions;

namespace SmartLibrarySystem;

class Program
{
    static void Main(string[] args)
    {
        Library mylib = new Library
        {
            Id = 1,
            Name = "My Library",
            Address = "Address 1"
        };
        LibraryService myLibraryService = new LibraryService(mylib);
        try
        {
            myLibraryService.AddBook(new Book
            {
                Id = 1,
                Title = "C# Basics",
                Author = "Lala",
                PageCount = 200,
                Category = BookCategory.Science
            });
            Console.WriteLine("Added successfully");
        }
        catch (BookAlreadyExistsException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        var book = myLibraryService.Get(1);
        Console.WriteLine(book.Title);


    }
}