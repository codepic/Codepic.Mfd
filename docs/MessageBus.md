---
title: Client-Host MessageBus
status: draft
lastUpdated: 2025-10-30
tags:
    - host
    - messaging
review_passes:
    vocabulary-review: 2025-10-30
---

# `MessageBus`: In-Process Pub-Sub for Vocabulary Messages

The `MessageBus` is a lightweight, in-process publish-subscribe infrastructure for routing and reacting to vocabulary messages on the server. It decouples command handling, data flow, and module communication by allowing multiple subscribers to listen for specific `command:label` topics.

---

## 🧠 Purpose

- Enable **modular message handling** across the system
- Support **vocabulary-driven events** and commands
- Allow **multiple subscribers** per topic
- Provide **loose coupling** between producers (executors/providers) and consumers (loggers, HUD agents, dispatchers)

---

## 🧱 Message Contract

Messages use the minimal client-host payload format:

```json
{
    "command": "codepic.events.clustercomms:clusterFound",
    "payload": {
        "parameters": { /* vocabulary-defined object */ },
        "timestamp": "2025-06-30T22:40:00Z"
    }
}
```

The `command` property combines vocabulary namespace and label separated by a colon. The `payload` contains a `parameters` object plus `timestamp`. Publishers and subscribers share the same `command` string as the topic key.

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
    void Subscribe(string topic, Func<object, Task> handler);
    void Unsubscribe(string topic, Func<object, Task> handler);
    void Publish(string topic, object payload);
}
```

### Usage Example

```csharp
_bus.Subscribe("codepic.events.clustercomms:clusterFound", async payload =>
{
    var clusterData = ((JObject)payload).ToObject<RegolithClusterData>();
    _logger.LogInformation(
        "Cluster found {@ClusterId} with primary ore {Ore}",
        clusterData.ScoutingFindId,
        clusterData.ShipRocks.First().Ores.First().Ore);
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

- Use a mock `IMessageBus` implementation and verify `Publish(topic, payload)` and `Subscribe(topic, handler)` invocations
- Simulate concurrent publishing with multiple subscribers
- Verify deserialization of the payload object into strong types
- Ensure subscribers gracefully ignore unexpected or malformed payloads

---

## 🔌 Integration Notes

If you use Dependency Injection:

- Register `MessageBus` as a singleton in the service container
- Consider allowing modules to register their subscribers at startup using DI

If using in a modular runtime:

- Allow late-bound subscription: components can dynamically subscribe to topics as they are loaded

---

## 🧱 Implementation Guidance

A simple implementation might use a `ConcurrentDictionary<string, List<Func<object, Task>>>` with thread-safe registration and parallel `Task.WhenAll()` execution per topic.

More advanced versions could add:

- ❇️ Middleware (pre-/post-hooks per message)
- 🚦 Topic-level filtering or policy
- 📊 Monitoring and metrics (messages published, per-topic fanout, latency)
- ⏳ TTL, retries, or backpressure mechanisms for high-load environments

---

Next: [Architecture.md →](./Architecture.md)
