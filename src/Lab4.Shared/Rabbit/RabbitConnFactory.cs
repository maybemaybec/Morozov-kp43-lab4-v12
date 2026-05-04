using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Lab4.Shared.Rabbit;

public interface IRabbitConnFactory
{
  IConnection Create();
}

public sealed class RabbitConnFactory : IRabbitConnFactory
{
  private readonly RabbitOptions _options;

  public RabbitConnFactory(IOptions<RabbitOptions> options)
  {
    _options = options.Value;
  }

  public IConnection Create()
  {
    var factory = new ConnectionFactory
    {
      HostName = _options.HostName,
      Port = _options.Port,
      UserName = _options.UserName,
      Password = _options.Password,
      VirtualHost = _options.VirtualHost,
      DispatchConsumersAsync = true,
    };

    return factory.CreateConnection();
  }
}

