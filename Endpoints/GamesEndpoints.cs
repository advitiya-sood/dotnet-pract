using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Dtos;
using WebApplication2.Models;

namespace WebApplication2.Endpoints;

public static class GamesEndpoints
{
    const string GetGameEndpointName = "GetGame";

    // private static  readonly List<GameDto> gamesList =
    // [
    //     new GameDto
    //     {
    //         Id = 1,
    //         Name = "Elden Ring",
    //         Genre = "Action RPG",
    //         Price = 59.99m,
    //         ReleaseDate = new DateOnly(2022, 2, 25)
    //     },
    //     new GameDto
    //     {
    //         Id = 2,
    //         Name = "Cyberpunk 2077",
    //         Genre = "RPG",
    //         Price = 49.99m,
    //         ReleaseDate = new DateOnly(2020, 12, 10)
    //     },
    //     new GameDto
    //     {
    //         Id = 3,
    //         Name = "Street Fighter 6",
    //         Genre = "Fighting",
    //         Price = 59.99m,
    //         ReleaseDate = new DateOnly(2023, 6, 2)
    //     }
    // ];

    //extension method
    public static void MapEndPoints(this WebApplication app)
    {

        var group = app.MapGroup("/games");
        
        group.MapGet("/", (GameStoreContext dbContext) =>
            dbContext.Games
                .Include(g => g.Genre)
                .ToList());
        

        group.MapGet("/{id}", (int id, GameStoreContext dbContext) =>

        {
            var game = dbContext.Games.Find(id);
            if (game is null)
                return Results.NotFound();
            
            var gameDto = new GameDto
            {
                Id = game.Id,
                Name = game.Name,
                GenreId = game.GenreId,
                Price = game.Price,
                ReleaseDate = game.ReleaseDate
            };
            return Results.Ok(gameDto);
        }).WithName(GetGameEndpointName);
        
        group.MapPost("/", (CreateGameDto newGame, GameStoreContext dbContext) =>
        {
            
            //entity mapping
            Game game = newGame.ToEntity();
            //cant provide dbcontext to the mapper so adding it here and not in mapper
            game.Genre = dbContext.Genre.Find(newGame.GenreId);

            dbContext.Games.Add(game);
            dbContext.SaveChanges();
            
            
         

            // professional way of sending the success status back to the user with the payload.
            // mapping a model to dto in extension method
            return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game.ToDto());
        });





        //     group.MapPut(("/{id}"), (CreateGameDto updatedGame, int id, GameStoreContext dbContext) =>
        //     {
        //         Console.WriteLine($"Updating::::::::::: {id}");
        //         var game = dbContext.Games.Find(id);
        //         if (game is null) return Results.NotFound();
        //         
        //         
        //         if (index != -1)
        //         {
        //             gamesList[index] = new GameDto()
        //             {
        //                 Id = id,
        //                 Name = updatedGame.Name,
        //                 Genre = dbContext.Genre.Find(updatedGame.GenreId),
        //                 Price = updatedGame.Price,
        //                 ReleaseDate = updatedGame.ReleaseDate
        //
        //             };
        //         }
        //         else  return Results.NotFound();
        //         return Results.NoContent();
        //     });
        //     
        //
        //     app.MapDelete("/games/{id}", (int id) =>
        //     {
        //         gamesList.RemoveAll(game => game.Id == id);
        //         return Results.NoContent();
        //     });
        // }
        //



// if you are using record in dto in place of class

// app.MapPost("/games", (CreateGameDto newGame) =>
// {
//
//     GameDto game = new(
//         gamesList.Count + 1,
//         newGame.Name,
//         newGame.Genre,
//         newGame.Price,
//         newGame.ReleaseDate
//     );
//
// } );
    }
}