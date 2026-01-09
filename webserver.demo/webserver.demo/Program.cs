var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.Use(async (httpcxt, next) =>
{
    await next();
    Console.WriteLine("Hello from first app.use");
});
app.Use(async (httpcxt, next) =>
{
    await next();
    Console.WriteLine("hello from second app.use ");
});
app.Use(async (httpcxt, next) =>
{
    await next();
    Console.WriteLine("hello from third app.use ");
});
app.MapGet("/", () => "Hello World");
app.Run();

