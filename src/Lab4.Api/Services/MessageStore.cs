using System.Collections.Concurrent;
using Lab4.Shared.Messaging;

namespace Lab4.Api.Services;

public interface IMessageStore
{
  void Save(MessageEnvelope message);
  MessageEnvelope? Get(Guid id);
}

public sealed class MessageStore : IMessageStore
{
  private readonly ConcurrentDictionary<Guid, MessageEnvelope> _storage = new();

  public void Save(MessageEnvelope message)
  {
    _storage[message.Id] = message;
  }

  public MessageEnvelope? Get(Guid id)
  {
    return _storage.TryGetValue(id, out var value) ? value : null;
  }
}

