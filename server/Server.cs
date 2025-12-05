namespace Server;
public class Server
{
    public Server(String[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        foreach (var path in new string[] { Path.Join(Environment.ProcessPath, "Properties", "launchSettings.json"), Path.Join(Environment.ProcessPath, "server", "Properties", "launchSettings.json") })
        {
            if (File.Exists(path))
            {
                try
                {
                    Log("Trying to load configuration at path " + path + "...");
                    builder.Configuration.AddJsonFile(path);
                }
                catch (Exception e)
                {
                    Log("Error loading configuration at path " + path + ": " + e.Message);
                    continue;
                }
                break;
            }
        }
        #if !DEBUG
        builder.WebHost.UseUrls("http://localhost:49164");
        #endif
        // Add services to the container.

        builder.Services.AddControllersWithViews();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
            

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller}/{action=Index}/{id?}");

        app.MapFallbackToFile("index.html");

        app.UseWebSockets();

        app.RunAsync();
    }
}
