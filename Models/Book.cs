namespace SmartLibrarySystem;

public class Book
{
    public int Id{get;set;}
    [MinLength(3)]
    public string? Title{get;set;}
    public int PageCount{get;set;}
    public string? Author { get; set; }
    public BookCategory Category{get;set;}
}