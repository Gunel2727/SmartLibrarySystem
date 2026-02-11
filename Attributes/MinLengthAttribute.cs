namespace SmartLibrarySystem;

public class MinLengthAttribute:Attribute
{
    public int Length {get; }
    public MinLengthAttribute(int length)
    {
        Length = length;
    }
}