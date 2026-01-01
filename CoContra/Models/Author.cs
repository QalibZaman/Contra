using System.ComponentModel.DataAnnotations;

namespace CoContra.Models;

public class Author:Entity
{
    [Required(ErrorMessage = "First name is required")]
    public string FirstName { get; set; }
    [Required(ErrorMessage = "Last name is required")]
    public string LastName { get; set; }
    public List<Book>? Books { get; set; }
}