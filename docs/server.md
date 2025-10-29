# Host (Local Server) Architecture

## 🧭 Overview

The host is the **local runtime** that ships in the `server/` directory. It orchestrates communication between MFD clients and the game rig, processes user commands, and streams telemetry—all while maintaining a lightweight footprint so it can run alongside *Star Citizen* on the same machine.

It is implemented as a **headless .NET Worker Service**, leveraging SignalR for communication and a provider-based execution model for modularity and extensibility. Any future relay (for example, an organization-wide bridge) will sit upstream of the host but is not implemented here.

## 🎯 Design Goals

- **Minimal footprint**: The host must not impact game performance. It runs alongside *Star Citizen* with low CPU and memory usage.
- **Instant responsiveness**: Commands must execute before the user’s eyes return to the game.
- **Pluggable architecture**: All core subsystems—command executors, data providers, protocols—are swappable via contract-based interfaces.
- **Extensible by design**: Third parties can extend the platform by publishing namespaces and schemas.

## 🧠 Responsibilities

- **Session Management**: Tracks connected clients, their states, and context.
- **Command Execution**: Routes validated commands to registered executors, based on application focus.
- **Telemetry Streaming**: Aggregates data from providers and streams updates to clients in real time.
- **Protocol Hosting**: Hosts SignalR hubs and potentially other protocols (WebSocket, MQTT).
- **Schema Enforcement**: Validates and interprets all messages using namespaces and well-known JSON schemas.

## 🔌 Key Components

### Worker Service Engine

```csharp
// .NET Worker Service entry point
public class MfdWorker : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Lifecycle logic here
    }
}
```

- Lifecycle managed via dependency injection
- No visual interface; runs as a background process

### SignalR Hub

- Manages real-time client-server communication
- Broadcasts messages, telemetry, and feedback events

### Command Executors

- Application-specific logic for executing commands
- Examples: AutoHotkey-based executor for Star Citizen, or Discord overlay tool
- Registered dynamically and gated by application focus

### Data Providers

- Live input sources (e.g., OCR engines, log parsers, GraphQL clients)
- Emit namespaced and schema-compliant data
- Stream structured data to connected clients in real time

### Message Contracts

- All communication follows a strict namespace + schema pattern
- Enables cross-protocol compatibility and extension safety

## 🧭 Extensibility

The host is an **open platform**, intentionally designed for third-party contributions:

Supported domains:
- **Custom command executors**
- **Game-specific data providers**
- **Protocol extensions**
- **Declarative UI components**

Author responsibilities:
- Declare unique namespaces
- Publish well-known JSON schemas
- Comply with extension interfaces and lifecycle hooks
- Avoid blocking logic or heavy runtime overhead

Platform guarantees:
- All messages are schema-validated
- Executor and provider interfaces are contract-based
- System remains stable and discoverable across versions

## 🚀 Future Enhancements

- Schema registry and live schema validation
- Provider auto-discovery
- Command queue persistence and retry logic
- Executor affinity scoring (choosing best executor based on latency or feature support)
- Game-specific extensions (Regolith mining overlays, org-based location sharing)

## Questions

### 1. Lifecycle Flow
How does the host determine when to start or stop a client session? Is there a formal handshake or is it soft-state based on SignalR connection alone?

### 2. Command Routing
When a client sends a command, how does the host determine which executor should receive it? Is it based solely on application focus, or does the namespace/schema hint at a preferred executor?

### 3. Schema Registry & Discovery
Do you envision a centralized registry (local or remote) for all published schemas and namespaces? Or will extensions ship their own .schema.json files?

### 4. Telemetry Granularity
Can Data Providers emit multiple types of data under the same namespace (e.g., sc.telemetry) with subtypes? Or do you prefer a more atomic namespace per signal?

### 5. Client Discovery of Capabilities
Should clients be able to query the host to discover available executors, providers, and message types at runtime? Or is everything preconfigured?

### 6. Security & Permissions
Do you plan on supporting permission levels—e.g., some commands only runnable by admins or members of a specific org role?