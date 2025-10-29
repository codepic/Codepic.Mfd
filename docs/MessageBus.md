# `MessageBus`: In-Process Pub-Sub for Vocabulary Messages

The `MessageBus` is a lightweight, in-process publish-subscribe infrastructure for routing and reacting to vocabulary messages on the server. It decouples command handling, data flow, and module communication by allowing multiple subscribers to listen for specific `namespace:label` message topics.

---

## 🧠 Purpose

- Enable **modular message handling** across the system
- Support **vocabulary-driven events** and commands
- Allow **multiple subscribers** per topic
- Provide **loose coupling** between producers (executors/providers) and consumers (loggers, HUD agents, dispatchers)

---

## 🧱 MessageEnvelope Contract

All messages follow the same structure:

```csharp
public class MessageEnvelope
{
    public string Namespace { get; set; }
    public string Label { get; set; }
    public object Payload { get; set; }
}
```

A message’s topic is defined by the `Namespace + ":" + Label` key.

---

## 🔑 Example Topics

| Topic                                               | Description                            |
|-----------------------------------------------------|----------------------------------------|
| `codepic.commandexecutors.clustercomms:connect`     | Connect command message from MFD       |
| `codepic.events.clustercomms:clusterFound`          | New cluster event from SignalR provider |
| `codepic.events.clustercomms:connected`             | Connection acknowledgment event        |

---

## 🧰 API: Publishing and Subscribing

### Interface

```csharp
public interface IMessageBus
{
    void Subscribe(string topic, Func<MessageEnvelope, Task> handler);
    void Unsubscribe(string topic, Func<MessageEnvelope, Task> handler);
    void Publish(MessageEnvelope message);
}
```

### Usage Example

```csharp
_bus.Subscribe("codepic.events.clustercomms:clusterFound", async message =>
{
    var payload = ((JObject)message.Payload).ToObject<RegolithClusterData>();
    Console.WriteLine($"Cluster ID: {payload.ScoutingFindId}, Ore: {payload.ShipRocks.First().Ores.First().Ore}");
});
```

You can safely register multiple subscribers to the same topic.

---

## 🧩 Wildcard Support (optional)

If needed, the bus can support prefix-based wildcard subscriptions like:

```csharp
_bus.Subscribe("codepic.events.clustercomms:*", handler);
```

This allows components to react to families of messages (e.g., all cluster events).

---

## ⚠️ Design Notes

- All handlers are async and **executed in parallel**
- There is **no built-in retry** or error propagation—each handler must fail independently
- Topic strings should follow vocabulary conventions and remain **stable over time**
- Avoid tight coupling between publishers and subscribers—**topics should be the contract**

---

## 🧪 Testing Tips

To test components that publish or react to messages:

- Use a mock `IMessageBus` implementation and verify `Publish()` and `Subscribe()` invocations
- Simulate concurrent publishing with multiple subscribers
- Verify deserialization of `MessageEnvelope.Payload` into strong types
- Ensure subscribers gracefully ignore unexpected or malformed messages

---

## 🔌 Integration Notes

If you use Dependency Injection:

- Register `MessageBus` as a singleton in the service container
- Consider allowing modules to register their subscribers at startup using DI

If using in a modular runtime:

- Allow late-bound subscription: components can dynamically subscribe to topics as they are loaded

---

## 🧱 Implementation Guidance

A simple implementation might use a `ConcurrentDictionary<string, List<Func<MessageEnvelope, Task>>>` with thread-safe registration and parallel `Task.WhenAll()` execution per topic.

More advanced versions could add:

- ❇️ Middleware (pre-/post-hooks per message)
- 🚦 Topic-level filtering or policy
- 📊 Monitoring and metrics (messages published, per-topic fanout, latency)
- ⏳ TTL, retries, or backpressure mechanisms for high-load environments

---

Next: [Architecture.md →](./Architecture.md)
