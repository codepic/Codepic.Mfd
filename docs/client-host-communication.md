---
title: Client-Host Communication Architecture
status: draft
lastUpdated: 2025-10-29
tags:
  - host
  - messaging
review_passes:
  vocabulary-review: 2025-10-30
---

# Client-Host Communication Architecture

## Scope

This document covers the SignalR-powered communication path between the MFD client and the local host. Relay integration and cross-host messaging live in separate documents under the relay scope.

## 📜 Background

Modern cockpit interfaces require immediate feedback loops between user inputs and game state. The MFD system relies on a **low-latency, schema-driven communication layer** that synchronizes the host and client in real time, enabling responsive interactions, dynamic updates, and protocol extensibility.

Rather than being monolithic, this layer is designed to remain agnostic to message meaning—acting as a reliable pipe for namespaced, schema-bound messaging. Whether the message toggles shields in Star Citizen, updates player telemetry, or declares a new macro verb, the communication layer transports it with consistent guarantees.

### Deployment Layers

- **Client ↔ Host**: Implemented in this repository. A client device connects to the local host (running on the same LAN as the game rig) over SignalR.

## 🎯 Design Philosophy

The communication layer is built around five core principles:

### 1. Simplicity by Default
The core is intentionally lightweight—minimal assumptions, predictable behavior, and no semantic interpretation. It handles message delivery and contract validation, not logic.

### 2. Bidirectional Symmetry
Clients and host communicate as peers over structured channels. Messages flow both ways with equal semantic structure and timing guarantees.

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

- Manages client-host connection lifecycles.
- Supports broadcasting, targeted delivery, and subscription-based message push.
- Offers minimal latency with async dispatch and in-memory message queues.
- Can be wrapped into alternative adapters via a transport interface.

## 🧠 Message Anatomy

The host accepts any JSON shape that satisfies the following minimum contract. Implementations may extend it with additional fields as needed.

```json
{
  "command": "codepic.host.ahk:jump",
  "payload": {
    "parameters": { "cooldown": 1.2 },
    "timestamp": "2025-06-30T22:40:00Z"
  }
}
```

This sample represents the AutoHotkey jump command: when published, the `AutoHotKeyCommandExecutor` simulates a space-bar press on the game rig via AutoHotkey.Interop, honoring an optional cooldown timer.

At minimum, local commands should include:
- `command`: vocabulary namespace and label combined as `command:label`, which defines the Host MessageBus topic. The colon separator is part of the topic key.
- `payload.parameters`: an object with the action parameters; the schema referenced by the vocabulary governs its shape.
- `payload.timestamp`: ISO 8601 timestamp in UTC, aiding replay and audit scenarios.

Optional additions include `payload.sender`, human-readable metadata, or response routing hints, but they are not required for the host to execute the instruction.

## ⚙️ Execution Chain

1. **SignalR Hub ingestion** — The MFD client posts the message above to the host’s SignalR hub. The hub treats the payload as opaque contract data and performs only schema validation.
2. **Host MessageBus publish** — The hub publishes the payload onto the `Host MessageBus` using the `command:label` key (for example `codepic.host.ahk:jump`). The message remains unchanged; no envelope adapter is involved on this local hop.
3. **CommandExecutor dispatch** — Any `CommandExecutor` that subscribed to that topic receives the payload. In this example the `AutoHotKeyCommandExecutor` listens to `codepic.host.ahk:*` and immediately triggers the mapped AutoHotkey routine through `AutoHotkey.Interop`.
4. **Optional fan-out** — Other subscribers (logging sinks, telemetry recorders, UI updaters) can react to the same publication, enabling side effects without coupling to the executor.

The chain ends once executors finish their work; responses or acknowledgements are optional and, when needed, are published as separate messages using their own vocabulary topics.
