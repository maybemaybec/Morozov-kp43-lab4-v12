namespace Lab4.Shared.Messaging;

public sealed record MessageEnvelope(
  Guid Id,
  DateTimeOffset CreatedAtUtc,
  string RoutingKey,
  string Payload
);

