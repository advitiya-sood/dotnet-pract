using System.ComponentModel.DataAnnotations;
using WebApplication2.Models;

namespace WebApplication2.Dtos;

// traditional dto classes
public class GameDto
{

    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; }
    // public string Genre { get; set; }
    public int GenreId { get; set; }
    
    [Range(0, 1000)]
    public decimal Price { get; set; }
    public DateOnly ReleaseDate { get; set; }
    
}


// Moder way  use records
// public record GameDto(
//     int Id,
//     [Required] string Name,
//     string Genre,
//     Decimal Price,
//     DateOnly ReleaseDate
//
// );
