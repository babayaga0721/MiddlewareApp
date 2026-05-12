var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseHttpsRedirection();

app.UseExceptionHandler("/error.html");

app.Use(async (context, next) =>
{
    Console.WriteLine("Request: " + context.Request.Method + " " + context.Request.Path);

    await next();

    Console.WriteLine("Response Status: " + context.Response.StatusCode);
});

app.Use(async (context, next) =>
{
    context.Response.Headers.Add("Content-Security-Policy",
        "default-src 'self'; script-src 'self'; style-src 'self';");

    await next();
});

app.UseDefaultFiles();

app.UseStaticFiles();

app.Run(async context =>
{
    await context.Response.WriteAsync("Welcome");
});

app.Run();