using Microsoft.Extensions.Logging;
using APIConnectedDatabaseApp.Data;
using APIConnectedDatabaseApp.Services;
using Microsoft.Extensions.DependencyInjection; 
namespace APIConnectedDatabaseApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddMauiBlazorWebView();
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        // API service (HttpClient)
        builder.Services.AddHttpClient<IApiService, ApiService>(c =>
        {
            c.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
        });

        // SQLite repo
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "appdata.db3");
        builder.Services.AddSingleton<IRepository<Models.Post>>(_ =>
            new SqlitePostRepository(dbPath));

        return builder.Build();
    }
}