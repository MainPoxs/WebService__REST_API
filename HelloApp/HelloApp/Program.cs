using HelloApp.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<AdPlatformService>(); 

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles(); //для обслуживания HTML, CSS, JS

//Загрузка площадок из файла
app.MapPost("/platforms", async (AdPlatformService service) =>
{
    Console.WriteLine("Получение POST запроса!");

    using var reader = new StreamReader("ListPlatforms.txt");
    var text = await reader.ReadToEndAsync();
    service.LoadFromText(text);
    return Results.Ok("Данные успешно загружены");

});
app.MapGet("/platforms", (AdPlatformService service) =>
{
    Console.WriteLine("Получение всех площадок!");
    return Results.Json(service.Platforms);
});

//Поиск площадок для заданной локации
app.MapGet("/platforms/{*location}", (string location, AdPlatformService service) =>
{
    Console.WriteLine("Получение конкретного GET запроса!");

    var platforms = service.FindPlatforms(location);
    if (platforms == null)
        return Results.NotFound("Площадки не найдены!");

    return Results.Json(platforms);
});
app.Run();

