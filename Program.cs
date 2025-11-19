using WireMock.Server;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Settings;

var server = WireMockServer.Start(new WireMockServerSettings
{
    Port = 9091,
    StartAdminInterface = true,   // http://localhost:9091/__admin
    ReadStaticMappings = false
});

Console.WriteLine("WireMock mock server running on http://localhost:9091");

server.Given(
    Request.Create()
        .WithPath("/api/cities")
        .UsingGet()
).RespondWith(
    Response.Create()
        .WithStatusCode(200)
        .WithHeader("Content-Type", "application/json")
        .WithBodyAsJson(new[]
        {
            new { id = 1, name = "Tbilisi", country  = "Georgia" },
            new { id = 2, name = "Batumi",    country  = "Georgia" },
            new { id = 3, name = "Telavi",    country  = "Georgia" }
        })
);


Console.WriteLine("\nPress ENTER to stop...");
Console.ReadLine();
server.Stop();
server.Dispose();
