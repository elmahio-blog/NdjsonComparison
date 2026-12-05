using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/products/stream", async (HttpContext context) =>
{
    context.Response.StatusCode = 200;
    context.Response.ContentType = "application/x-ndjson";

    await JsonSerializer.SerializeAsyncEnumerable(
        context.Response.Body,
        GetProductsAsync(context.RequestAborted),
        topLevelValues: true,
        cancellationToken: context.RequestAborted);
});

app.Run();

static async IAsyncEnumerable<Product> GetProductsAsync(
    [System.Runtime.CompilerServices.EnumeratorCancellation]
    CancellationToken cancellationToken = default)
{
    for (int i = 1; i <= 10; i++)
    {
        cancellationToken.ThrowIfCancellationRequested();

        await Task.Delay(500, cancellationToken);

        yield return new Product(
            i,
            $"Product {i}",
            100 + i * 10);
    }
}

record Product(int Id, string Name, decimal Price);