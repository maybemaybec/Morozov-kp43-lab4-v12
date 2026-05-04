namespace Lab4.Api.Models;

public sealed class PublishMessageRequest
{
  public required string RoutingKey { get; init; }
  public required string Payload { get; init; }
}

