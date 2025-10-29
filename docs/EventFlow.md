# EventFlow: Message Lifecycle Example (`clusterFound`)

This document provides a concrete walkthrough of a single event—`clusterFound`—to illustrate how a message flows through the MFD server infrastructure.

The goal is to give contributors a clear, start-to-finish understanding of how messages are received, processed, and broadcast.

---

## 🛰️ Step 1: External Event Received

The `ClusterCommsProvider`, which is connected to the SignalR hub, receives a new `clusterFound` event.

```csharp
_hubConnection.On<RegolithClusterData>("clusterFound", HandleClusterFound);
```

---

## 📝 Step 2: Vocabulary Message Assembled

The handler transforms the incoming payload into a `MessageEnvelope` structured by the active vocabulary schema.

```csharp
var message = new MessageEnvelope
{
    Namespace = "codepic.events.clustercomms",
    Label = "clusterFound",
    Payload = new
    {
        actor = new { name = "clustercomms.provider" },
        verb = new { id = "https://codepic.github.io/Mfd.Vocab/verbs/clusterFound" },
        @object = new { id = $"https://codepic-mfd.azurewebsites.net/cluster/{data.ScoutingFindId}" },
        timestamp = DateTime.UtcNow,
        data = data
    }
};
```

---

## 📣 Step 3: Message Published to Bus

The provider pushes the event into the in-process `IMessageBus`.

```csharp
_bus.Publish(message);
```

---

## 📡 Step 4: Subscribers React to Topic

Any component that has subscribed to `codepic.events.clustercomms:clusterFound` will receive the message via async handler.

```csharp
_bus.Subscribe("codepic.events.clustercomms:clusterFound", async msg =>
{
    var clusterData = ((JObject)msg.Payload).ToObject<RegolithClusterData>();
    await telemetryLogger.WriteAsync(clusterData);
});
```

This can include:

- HUD overlays
- Dispatchers or mission planners
- Logging or telemetry sinks
- Real-time diagnostics

---

## 🧪 Step 5: Schema Validation

If enabled, the `clusterFound` payload is validated against `VocabularyManifest/clusterFound.json` to ensure conformance.

This prevents propagation of malformed events and ensures consistent handling across the system.

---

## ✅ Result

The `clusterFound` event:

- Originated from an external SignalR stream
- Was wrapped in a vocabulary-compliant `MessageEnvelope`
- Fan-out dispatched to subscribers via the in-process bus
- Delivered structured, validated data with strong typing

---

This is the backbone of event propagation in the MFD architecture.
