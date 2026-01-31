using WebApplication2.Dtos;
using WebApplication2.Models;

namespace WebApplication2.Data;


// mapper extension method
public static class GameMapping
{
    // mapping from dto to Entity(db-model)
    public static Game ToEntity(this CreateGameDto gameDto)
    {
        return new Game()
        {
            Name = gameDto.Name,
            GenreId = gameDto.GenreId,
            Price = gameDto.Price,
            ReleaseDate = gameDto.ReleaseDate
        };
        
    }
    
    //mapping from model to dto
    public static GameResponseDto ToDto(this Game game)
    {
        var dto = new  GameResponseDto()
        {
            Name=game.Name
        };
        return dto;
    }
    
}