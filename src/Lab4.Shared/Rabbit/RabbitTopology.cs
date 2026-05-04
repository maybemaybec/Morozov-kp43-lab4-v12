namespace Lab4.Shared.Rabbit;

public sealed class RabbitTopology
{
  public const string SectionName = "Topology";

  public required ExchangeCfg Task1Direct { get; init; }
  public required ExchangeCfg Task2Topic { get; init; }

  public List<BindingCfg> Bindings { get; init; } = new();
}

public sealed class ExchangeCfg
{
  public required string Name { get; init; }
  public required string Type { get; init; }
  public bool Durable { get; init; } = true;
  public bool AutoDelete { get; init; } = false;
}

public sealed class BindingCfg
{
  public required string ExchangeName { get; init; }
  public required string QueueName { get; init; }
  public bool QueueDurable { get; init; } = true;
  public bool QueueAutoDelete { get; init; } = false;
  public bool QueueExclusive { get; init; } = false;

  public required string RoutingKeyOrPattern { get; init; }
}

