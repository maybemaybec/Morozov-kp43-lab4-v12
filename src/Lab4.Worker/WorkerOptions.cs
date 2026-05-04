namespace Lab4.Worker;

public sealed class WorkerOptions
{
  public const string SectionName = "Worker";

  public required string QueueName { get; init; }
}

