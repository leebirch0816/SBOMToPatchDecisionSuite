using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var audit = new ConcurrentQueue<object>();

app.MapGet("/health", () => Results.Ok(new { status="ok" }));

app.MapPost("/items", (HttpContext ctx, ItemCreate req) =>
{
    var id = Guid.NewGuid().ToString("N");
    var evt = new {
        eventType = "ITEM_CREATED",
        at = DateTimeOffset.UtcNow,
        requestId = ctx.TraceIdentifier,
        ip = ctx.Connection.RemoteIpAddress?.ToString(),
        itemId = id,
        payload = new { req.Name, req.Value }
    };
    audit.Enqueue(evt);
    return Results.Created($"/items/{id}", new { id });
});

app.MapGet("/audit", () => Results.Ok(audit.ToArray()));

app.Run();

record ItemCreate(string Name, string Value);
