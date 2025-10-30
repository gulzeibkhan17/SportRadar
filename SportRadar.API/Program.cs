using SportRadar.API.DependencyInjection;
using SportRadar.API.Extensions;
using SportRadar.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSportradarDependencies();

var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var provider = scope.ServiceProvider;
    await provider.SeedInitialBetsAsync();
}

app.Run();
public partial class Program { }//made public for unit testing