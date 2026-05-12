using gRPC_Server.Services;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using System.IO.Pipes;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options =>
{
	options.ListenNamedPipe("astroMathPipe", listenOptions =>
	{
		listenOptions.Protocols = HttpProtocols.Http2;
	});
});

// Add services to the container.
builder.Services.AddGrpc();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<CalculateService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
