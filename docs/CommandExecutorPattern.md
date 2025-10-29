---
title: Command Executor Pattern
status: draft
lastUpdated: 2025-10-30
tags:
    - host
    - messaging
review_passes:
    vocabulary-review: 2025-10-30
---

# CommandExecutor Pattern

This design document outlines the **Command Executor Pattern** used in the MFD host architecture. It explains how command routing, message scoping, and task isolation are implemented for handling explicit client requests.

---

## 🎯 Purpose

A **CommandExecutor** is responsible for reacting to a structured, vocabulary-defined message that represents an intent. It typically:

- Handles **short-lived operations** with a direct goal (e.g. “connect to this SignalR hub”)
- Produces **side effects** (such as initializing a provider, storing telemetry, or emitting confirmation events)
- Operates within the vocabulary-based routing infrastructure (using `command:label` topics)

This design keeps business logic **intentionally sharp and atomic**, separated from any long-running coordination.

---

## 🏗️ Architectural Role

| Component         | Role                                                 |
|------------------|------------------------------------------------------|
| `CommandExecutor`| Accepts and executes vocabulary-driven commands       |
| `DataProvider`   | Manages long-lived external communication or streams |
| `MessageBus`     | Routes and fans out messages within the host        |

---

## 📦 Vocabulary-Based Routing

Executors are registered against specific topics:

```csharp
bus.Subscribe("codepic.commandexecutors.clustercomms:connect", async payload =>
{
    var command = ((JObject)payload).ToObject<SignalRConnectPayload>();
    var executor = new SignalRConnectionExecutor(...);
    await executor.ConnectAsync(command);
});
```

The executor method should match the label (`connect`) and only access scoped dependencies. Local handlers receive the minimal payload defined in the vocabulary (no envelope wrapping).

---

## 📜 Lifecycle Characteristics

- ✅ Triggered once per message
- ✅ Stateless and safe to reuse
- ✅ Emits events through `_bus.Publish(...)`
- ✅ Does not persist connections or hold shared state
- ❌ Does not handle external streams (leave to providers)

---

## 🔌 Example Implementation

See [`CommandExecutor.md`](./CommandExecutor.md) for a concrete implementation of a `connect` executor that spins up a `ClusterCommsProvider`.

---

## 🧭 Naming & Organization

- One executor class per domain (`AutoHotkeyJumpCommandExecutor`, `TelemetryCaptureCommandExecutor`, etc.)
- Method name **must match** vocabulary label: `connect(...)`, `scan(...)`, `dispatch(...)`
- Validators (if any) should run _before_ business logic in the executor

---

## 🧠 Why This Pattern?

- It enables a **modular message-routing engine**: just plug in the executor and route to it
- Separates **short-lived orchestration** from **long-lived data handling**
- Keeps vocabulary, logic, and message flow aligned across the host

---

## ✅ Summary

Command Executors are sharp-edged tools: they receive intent and act fast. They don’t coordinate streams or manage state. That’s someone else’s job.

They embody the principle:  
**“Commands are quick; data is slow.”**
