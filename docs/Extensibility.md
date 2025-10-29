# Extensibility: Adding New Vocabulary, Executors, Providers & Subscribers

This document explains how to extend the MFD platform by adding new message types, component handlers, and event streams. The system is intentionally vocabulary-driven, modular, and message-first to support safe and consistent extensibility.

---

## 🧩 Extension Points

| Element        | You Can Add...                         | Where It’s Used                                |
|----------------|-----------------------------------------|------------------------------------------------|
| Vocabulary     | New message types (command or event)    | For schema validation and routing              |
| Executor       | A handler for a new command             | MessageBus subscription                        |
| Provider       | Stream processor for external events    | Long-lived SignalR, polling, or hub clients    |
| Subscriber     | Passive listeners to message topics     | Loggers, workflows, reactions                  |

---

## ✳️ 1. Add a New Vocabulary

1. Create a new `.json` file in `VocabularyManifest/`
2. Follow the schema pattern:  
   - Define `vocabulary`, `label`, `description`, `payloadSchemaType`, `payloadSchema`, and `version`
3. Validate with CI/test tools
4. Optionally: document in `Vocabulary.md`

This schema becomes the **contract** that the Executor or Provider must conform to when handling or emitting messages.

---

## 🛠️ 2. Implement a New Command Executor

1. Create a class like `TelemetryUploadExecutor`
2. Define a method whose name matches the `label` (e.g. `upload`)
3. Inject dependencies in constructor (e.g. `IMessageBus`, services)
4. Publish follow-up events or activate providers if needed

```csharp
public class TelemetryUploadExecutor
{
    public async Task upload(TelemetryUploadPayload payload)
    {
        // Do work
        _bus.Publish(...);
    }
}
```

5. Subscribe the executor in startup/boot logic:

```csharp
_bus.Subscribe("codepic.commandexecutors.telemetry:upload", async msg =>
{
    var payload = Deserialize<TelemetryUploadPayload>(msg.Payload);
    await executor.upload(payload);
});
```

---

## 🔌 3. Create a New Provider

Providers are for long-lived, passive listeners (SignalR, WebSockets, queues).

1. Build a class like `TelemetryInboundProvider`
2. Inject the message bus
3. Register hub/event listeners
4. Emit `MessageEnvelope`s conforming to a vocabulary

> See `DataProvider.md` for a full SignalR-driven example.

---

## 👂 4. Add a Subscriber

Passive consumers can plug into any topic via the in-process bus:

```csharp
_bus.Subscribe("codepic.events.telemetry:newPacket", async msg =>
{
    var packet = ((JObject)msg.Payload).ToObject<TelemetryPacket>();
    await auditLog.WriteAsync(packet);
});
```

Multiple subscribers can listen to the same topic with zero config collision.

---

## ✅ Tips for Extending Safely

- ✅ Use a new vocabulary for every command or event
- ✅ Validate your outbound messages using the schema
- ✅ Keep Executors short-lived; push streams to Providers
- ✅ Log and isolate failures in subscribers

---

## 📌 Registry (Optional)

If you create many vocabularies or components:

- Maintain a `vocabulary-index.json` for discovery
- Register Providers with a central lifecycle or config system
- Document commands, events, and their flow

---

## 🔚 Summary

Extensibility in this system follows four rules:

1. **Define vocabulary first** — Schema is the source of truth
2. **Route by topic** — `namespace:label` governs everything
3. **Separate intent from effect** — Executors and Providers play different roles
4. **Keep it modular** — Plug in, subscribe, publish, move on

Build boldly—the system is ready.
