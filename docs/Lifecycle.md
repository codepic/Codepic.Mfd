---
title: Host Lifecycle
status: draft
lastUpdated: 2025-10-30
tags:
    - host
    - messaging
review_passes:
    vocabulary-review: 2025-10-30
---

# Lifecycle: Startup, Initialization, and Teardown

This document outlines the runtime lifecycle of the MFD host components, with a focus on how Command Executors, Data Providers, and the Message Bus are initialized, activated, and safely disposed.

---

## 🚀 Startup Sequence

### 1. Service Registration (Composition Root)

At startup, the host registers shared infrastructure and components into the DI container.

- `MessageBus` is registered as a singleton
- Command Executors are transient or scoped
- Data Providers (e.g. `ClusterCommsProvider`) are registered if lifecycle-managed centrally

```csharp
services.AddSingleton<IMessageBus, InMemoryMessageBus>();
services.AddTransient<SignalRConnectionExecutor>();
services.AddSingleton<ProviderRegistry>();
```

---

### 2. Executor Subscription

On application boot, each Command Executor is bound to a topic via the Message Bus.

This can be done in `Startup.cs`, `Program.cs`, or via a subscriber initializer module.

```csharp
bus.Subscribe("codepic.commandexecutors.clustercomms:connect", async payload =>
{
    var command = ((JObject)payload).ToObject<SignalRConnectPayload>();
    var executor = serviceProvider.GetRequiredService<SignalRConnectionExecutor>();
    await executor.ConnectAsync(command);
});
```

---

### 3. Provider Activation (Optional)

Some Providers are started proactively (e.g. system monitors, ambient sensors), while others are started on-demand via a `connect` command.

If centrally managed, a `ProviderRegistry` might hold references and ensure singleton activation.

---

## 🛑 Shutdown Sequence

### 1. Graceful Teardown

If providers or SignalR connections require cleanup:

- Implement `IDisposable` or `IAsyncDisposable`
- Dispose the hub connection and deregister from the message bus

```csharp
public async ValueTask DisposeAsync()
{
    await _hubConnection.StopAsync();
    await _hubConnection.DisposeAsync();
}
```

### 2. Deregistration

Remove bus handlers if they outlive component lifetimes. This is rarely needed if all bindings are scoped to application lifetime.

---

## 🧩 Hot Reload & Dynamic Modules (Optional)

If your architecture supports dynamic runtime components:

- Subscriptions can be added/removed at runtime
- Providers can be swapped using factory or plugin pattern
- The bus handles dynamic registration gracefully

---

## ✅ Summary

| Lifecycle Phase   | Responsibility                                           |
|-------------------|-----------------------------------------------------------|
| Startup           | Register message bus, subscribe Executors, optionally pre-wire Providers |
| Runtime           | Messages flow via vocabulary topics to Executor/Provider |
| Shutdown          | Disconnect Providers, dispose hub connections, clean bus handlers if needed |

This modular lifecycle enables reactive, plug-and-play components in a vocabulary-driven environment.
