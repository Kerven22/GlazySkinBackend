using Microsoft.VisualBasic;

namespace GlazySkinBackend.Extentions;

public static class OriginExtentions
{
    public static void AddOriginExtentions(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddCors(options =>
        {
            options.AddPolicy("myPolicy", config =>
            {
                config.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        }); 
    }
}