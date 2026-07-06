using Microsoft.AspNetCore.Builder;
using Fitko.API.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Fitko.API;

public class Startup
{
    private const string AngularDevelopmentCorsPolicy = "AngularDevelopment";

    public Startup(IConfiguration configuration, IWebHostEnvironment environment)
    {
        Configuration = configuration;
        Environment = environment;
    }

    public IConfiguration Configuration { get; }
    public IWebHostEnvironment Environment { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddCors(options =>
        {
            options.AddPolicy(AngularDevelopmentCorsPolicy, policy =>
            {
                policy
                    .WithOrigins("http://localhost:4200", "http://127.0.0.1:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddFitkoData(Configuration, Environment.ContentRootPath);
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors(AngularDevelopmentCorsPolicy);

        app.UseEndpoints(endpoints => 
        {
            endpoints.MapControllers();
        });
    }
}
