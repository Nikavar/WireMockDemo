using WireMock.Server;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Settings;
using System.Threading;
using System;

// PORT გარემოს ცვლადიდან (Railway-ზე)
// ლოკალზე თუ არ არის, საჭიროა შევარჩიოთ პორტ 8080.
var portEnv = Environment.GetEnvironmentVariable("PORT");
int port = 8090;

//if (!string.IsNullOrEmpty(portEnv) && int.TryParse(portEnv, out var parsed))
//{
//    port = parsed; // Railway-ზე აქ მოვა 80xx
//}

var server = WireMockServer.Start(new WireMockServerSettings
{
    Urls = [$"http://0.0.0.0:{port}"],  // !!! 0.0.0.0 აუცილებელია
    StartAdminInterface = true,
    ReadStaticMappings = false
});

Console.WriteLine($"WireMock mock server running on http://0.0.0.0:{port}");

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
            new { id = 2, name = "Batumi",  country  = "Georgia" },
            new { id = 3, name = "Rustavi", country = "Georgia" },
            new { id = 4, name = "Kutaisi", country = "Georgia" },
            new { id = 5, name = "Gori", country = "Georgia" },
            new { id = 6, name = "Poti", country = "Georgia" },
            new { id = 7, name = "Zugdidi", country = "Georgia" },
            new { id = 8, name = "Khashuri", country = "Georgia" },
            new { id = 9, name = "Kobuleti", country = "Georgia" },
            new { id = 10, name = "Marneuli", country = "Georgia" },
            new { id = 11, name = "Samtredia", country = "Georgia" },
            new { id = 12, name = "Zestaponi", country = "Georgia" },
            new { id = 13, name = "Telavi", country = "Georgia" },
            new { id = 14, name = "Akhaltsikhe", country = "Georgia" },
            new { id = 15, name = "Senaki", country = "Georgia" },
            new { id = 16, name = "Ozurgeti", country = "Georgia" },
            new { id = 17, name = "Kaspi", country = "Georgia" },
            new { id = 18, name = "Gardabani", country = "Georgia" },
            new { id = 19, name = "Chiatura", country = "Georgia" },
            new { id = 20, name = "Borjomi", country = "Georgia" },
            new { id = 21, name = "Sagarejo", country = "Georgia" },
            new { id = 22, name = "Kvareli", country = "Georgia" },
            new { id = 23, name = "Bolnisi", country = "Georgia" },
            new { id = 24, name = "Tkibuli", country = "Georgia" },
            new { id = 25, name = "Khoni", country = "Georgia" },
            new { id = 26, name = "Akhalkalaki", country = "Georgia" },
            new { id = 27, name = "Tskaltubo", country = "Georgia" },
            new { id = 28, name = "Mtskheta", country = "Georgia" },
            new { id = 29, name = "Gurjaani", country = "Georgia" },
            new { id = 30, name = "Dusheti", country = "Georgia" },
            new { id = 31, name = "Kareli", country = "Georgia" },
            new { id = 32, name = "Lanchkhuti", country = "Georgia" },
            new { id = 33, name = "Akhmeta", country = "Georgia" },
            new { id = 34, name = "Lagodekhi", country = "Georgia" },
            new { id = 35, name = "Dedoplistsqaro", country = "Georgia" },
            new { id = 36, name = "Sachkhere", country = "Georgia" },
            new { id = 37, name = "Vale", country = "Georgia" },
            new { id = 38, name = "Tsnori", country = "Georgia" },
            new { id = 39, name = "Terjola", country = "Georgia" },
            new { id = 40, name = "Tetritsqaro", country = "Georgia" },
            new { id = 41, name = "Abasha", country = "Georgia" },
            new { id = 42, name = "Ninotsminda", country = "Georgia" },
            new { id = 43, name = "Martvili", country = "Georgia" },
            new { id = 44, name = "Tsalka", country = "Georgia" },
            new { id = 45, name = "Vani", country = "Georgia" },
            new { id = 46, name = "Khobi", country = "Georgia" },
            new { id = 47, name = "Dmanisi", country = "Georgia" },
            new { id = 48, name = "Tsalenjikha", country = "Georgia" },
            new { id = 49, name = "Baghdati", country = "Georgia" },
            new { id = 50, name = "Oni", country = "Georgia" },
            new { id = 51, name = "Ambrolauri", country = "Georgia" },
            new { id = 52, name = "Sighnaghi", country = "Georgia" },
            new { id = 53, name = "Jvari", country = "Georgia" },
            new { id = 54, name = "Tsageri", country = "Georgia" }
            new { id = 1000, name = "Other", country: "Georgia" }
        })
);

Thread.Sleep(Timeout.Infinite);

server.Stop();
server.Dispose();
