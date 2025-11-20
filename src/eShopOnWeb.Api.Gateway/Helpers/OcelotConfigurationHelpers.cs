using Ocelot.Configuration.File;

namespace eShopOnWeb.Api.Gateway.Helpers;

public static class OcelotConfigurationHelpesr
{
  public static Dictionary<string, Uri> EnvironmentVaribaleToHostTable(string envValue)
  {
    Dictionary<string, Uri> result = new Dictionary<string, Uri>();

    string[] bindings = envValue.Split(';');

    foreach ((string binding, int index) in bindings.Select((binding, index) => (binding, index)))
    {
      string[] components = binding.Split('=');
      string? placeholder = components.FirstOrDefault();
      string? host = components.Skip(1).FirstOrDefault();

      if (string.IsNullOrWhiteSpace(placeholder) ||
          string.IsNullOrWhiteSpace(host) ||
          !Uri.TryCreate(host, UriKind.Absolute, out Uri? hostUri))
        throw new InvalidOperationException("Invalid host at index: " + index);

      result[placeholder] = hostUri;
    }

    return result;
  }

  public static IServiceCollection ConfigureDownstreamHostAndPortsPlaceholders(
    this IServiceCollection services,
    Dictionary<string, Uri> hosts
  )
  {
    services.PostConfigure<FileConfiguration>(fileConfiguration =>
    {
      foreach (FileRoute route in fileConfiguration.Routes)
      {
        ConfigureRote(route, hosts);
      }
    });

    return services;
  }

  private static void ConfigureRote(FileRoute route, Dictionary<string, Uri> hosts)
  {
    foreach (FileHostAndPort hostAndPort in route.DownstreamHostAndPorts)
    {
      string host = hostAndPort.Host;
      if (host.StartsWith("{") && host.EndsWith("}"))
      {
        string placeHolder = host.TrimStart('{').TrimEnd('}');
        if (hosts.TryGetValue(placeHolder, out var uri))
        {
          route.DownstreamScheme = uri.Scheme;
          hostAndPort.Host = uri.Host;
          hostAndPort.Port = uri.Port;
        }
      }
    }
  }
}

