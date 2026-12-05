using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/products/stream", async (HttpContext context) =>
{
    context.Response.StatusCode = 200;
    context.Response.ContentType = "application/x-ndjson";

    await foreach (var product in GetProductsAsync(
                       context.RequestAborted))
    {
        await JsonSerializer.SerializeAsync(
            context.Response.Body,
            product,
            cancellationToken: context.RequestAborted);

        await context.Response.WriteAsync(
            "\n",
            context.RequestAborted);

        await context.Response.Body.FlushAsync(
            context.RequestAborted);
    }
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