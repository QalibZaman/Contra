namespace CoContra.Models;

public class Book:Entity
{
    public string Title { get; set; }
    public int? AuthorId { get; set; }
    public Author Author { get; set; }
}