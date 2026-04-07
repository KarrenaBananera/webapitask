using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();

app.MapGet("/sarotnik_protonmail_com", (BigInteger? x, BigInteger? y) =>
{
    if (x is null || y is null)
        return "NaN";
    if (x <= 0 || y <= 0)
        return "NaN";

    BigInteger i = 1;
    while(true)
    {
        if (i % x == 0 && i % y == 0)
            return $"{i}";
        i++;
    }
});

app.UseExceptionHandler(handler =>
{
	handler.Run(async context =>
	{
        context.Response.StatusCode = 200;
        await context.Response.WriteAsync("NaN");
	});
});

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Run($"http://*:{port}");

