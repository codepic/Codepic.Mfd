---
title: EventFlow Lifecycle Example
status: draft
lastUpdated: 2025-10-30
tags:
    - host
    - messaging
review_passes:
    vocabulary-review: 2025-10-30
---

# EventFlow: Message Lifecycle Example (`clusterFound`)

This document provides a concrete walkthrough of a single event—`clusterFound`—to illustrate how a message flows through the MFD host infrastructure.

The goal is to give contributors a clear, start-to-finish understanding of how messages are received, processed, and broadcast.

---

## 🛰️ Step 1: External Event Received

The `ClusterCommsProvider`, which is connected to the SignalR hub, receives a new `clusterFound` event.

```csharp
_hubConnection.On<RegolithClusterData>("clusterFound", HandleClusterFound);
```

---

## 📝 Step 2: Vocabulary Payload Prepared

The handler prepares the minimal vocabulary payload. No envelope wrapping is required for local dispatch.

```csharp
var payload = new
{
    parameters = data,
    timestamp = DateTime.UtcNow
};
```

---

## 📣 Step 3: Message Published to Bus

The provider pushes the event into the in-process `IMessageBus` using the vocabulary topic.

```csharp
_bus.Publish("codepic.events.clustercomms:clusterFound", payload);
```

---

## 📡 Step 4: Subscribers React to Topic

Any component that has subscribed to `codepic.events.clustercomms:clusterFound` will receive the message via async handler.

```csharp
_bus.Subscribe("codepic.events.clustercomms:clusterFound", async payload =>
{
    var clusterData = ((JObject)payload).ToObject<RegolithClusterData>();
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

This prevents propagation of malformed events and ensures consistent handling across the host.

---

## ✅ Result

The `clusterFound` event:

- Originated from an external SignalR stream
- Was published directly onto the Host MessageBus using its `command:label` topic
- Fan-out dispatched to subscribers via the in-process bus
- Delivered structured, validated data with strong typing

---

This is the backbone of event propagation in the MFD architecture.
