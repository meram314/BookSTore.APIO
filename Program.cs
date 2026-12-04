using BookSTore.APIO.Extension;
using BookSTore.APIO.Utilities.DbInitializer;

namespace BookSTore.APIO
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register Services
            builder.Services.RegisterConfig(builder.Configuration);

            // Controllers
            builder.Services.AddControllers();

            // OpenAPI
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // DbInitializer
            using (var scope = app.Services.CreateScope())
            {
                var dbInitializer = scope.ServiceProvider
                    .GetRequiredService<IDbInitializer>();

                await dbInitializer.InitializeAsync();
            }

            // HTTP Pipeline
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
