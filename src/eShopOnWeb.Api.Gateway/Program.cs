using eShopOnWeb.Api.Gateway.Helpers;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
  .AddOcelot();
builder.Services
  .AddOcelot(builder.Configuration);

var hosts = Environment.GetEnvironmentVariable("HOSTS", EnvironmentVariableTarget.Process) ?? "";
var hostConfiguration = OcelotConfigurationHelpesr.EnvironmentVaribaleToHostTable(hosts);

builder.Services.ConfigureDownstreamHostAndPortsPlaceholders(hostConfiguration);

var app = builder.Build();

await app.UseOcelot();

app.Run();
