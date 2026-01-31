namespace WebApplication2.Data;

//extension method to migrate db whenever the app starts.
public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        dbContext.Database.EnsureCreated();
    }
}