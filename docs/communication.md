# Communication Architecture Documentation

## 📜 Background

Modern cockpit interfaces require immediate feedback loops between user inputs and game state. The MFD system relies on a **low-latency, schema-driven communication layer** that synchronizes the server and client in real time, enabling responsive interactions, dynamic updates, and protocol extensibility.

Rather than being monolithic, this layer is designed to remain agnostic to message meaning—acting as a reliable pipe for namespaced, schema-bound messaging. Whether the message toggles shields in Star Citizen, updates player telemetry, or declares a new macro verb, the communication layer transports it with consistent guarantees.

### Deployment Layers

- **Client ↔ Host**: Implemented in this repository. A client device connects to the local host (running on the same LAN as the game rig) over SignalR.
- **Host ↔ Relay**: Future work. Relays bridge multiple hosts (for example, across an organization) and reuse the same vocabulary contracts, but that layer is out of scope for this codebase.

## 🎯 Design Philosophy

The communication layer is built around five core principles:

### 1. Simplicity by Default
The core is intentionally lightweight—minimal assumptions, predictable behavior, and no semantic interpretation. It handles message delivery and contract validation, not logic.

### 2. Bidirectional Symmetry
Clients and servers communicate as peers over structured channels. Messages flow both ways with equal semantic structure and timing guarantees.

### 3. Schema-Driven Contracts
Messages are only accepted and propagated if they match a known schema. These schemas are linked to message namespaces and published by contributors.

### 4. Protocol-Neutral Architecture
While SignalR is the default transport today, the layer can be swapped for others (e.g. WebSocket, MQTT, IPC). This modularity future-proofs the system.

### 5. Extensibility via Vocabularies
Message semantics are not hard-coded. Contributors define **vocabularies**—declarative bundles of namespaces and schemas—which Command Executors, Data Providers, and clients may opt into. Vocabulary handling lives outside the communication core but is supported by its message routing and validation model.

## 🚧 Constraints

- No hardcoded message types—communication is contract-bound via schemas.
- No built-in routing logic—dispatch decisions are delegated to command and data subsystems.
- No session persistence assumptions—connections are event-driven and ephemeral.
- No semantic obligations—the layer doesn’t interpret message meaning.

## 🔌 Transport Backbone

Currently powered by **SignalR**, the communication layer:

- Manages client-server connection lifecycles.
- Supports broadcasting, targeted delivery, and subscription-based message push.
- Offers minimal latency with async dispatch and in-memory message queues.
- Can be wrapped into alternative adapters via a transport interface.

## 🧠 Message Anatomy

All messages share the following structure:

```json
{
  "namespace": "sc.command.jump",
  "schema": "https://schemas.codepic.io/sc/command/jump.json",
  "payload": {
    "sender": "client:042",
    "parameters": { "key": "J", "cooldown": 1.2 },
    "timestamp": "2025-06-30T22:40:00Z"
  }
}
```

Each message:
- Must declare a unique namespace
- References a published JSON schema
- Contains a typed payload, timestamp, and sender identity

## 🔮 Future Possibilities

- Transport registry for protocol plug-ins
- Quality-of-Service tiers to separate critical vs ambient traffic
- Schema discovery API for introspection and dynamic UI logic
- Debug mode for tracing message flow, testing contracts, and replaying sequences

