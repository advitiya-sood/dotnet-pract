using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Dtos;

public class CreateGameDto
{
    [Required]
    [StringLength(6, ErrorMessage ="Letters should be between 5 and 20")]
    public String Name { get; set; }
    
    public int GenreId { get; set; }
    
    [Range(0, 1000)]
    public Decimal Price { get; set; }
    public DateOnly ReleaseDate { get; set; }
}