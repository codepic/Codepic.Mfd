# Codepic Star Citizen MFD: Design Principles & Architecture

Welcome to the Codepic Star Citizen MFD project! This platform enables the creation of advanced, real-time Multi-Function Display (MFD) interfaces for Star Citizen, supporting extensibility, modularity, and cross-device compatibility.

---

## Design Principles

The system is built on the following core principles:

- **Simplicity is Sacred:** Prioritize clarity and robustness over complexity. [See Manifesto](docs/MANIFESTO.md)
- **Extension, Not Control:** The platform empowers contributors to extend and shape the system through clean contracts and vocabularies.
- **Schema-Driven Messaging:** All communication is validated against published schemas, ensuring safety and predictability. [See Vocabulary System](docs/vocabularies.md)
- **Discoverable by Design:** Message types, UI panels, and vocabularies are self-describing and well-documented.
- **Transparency & Modularity:** Components are loosely coupled, with clear message routing and observable behavior.

For a full statement of philosophy, see the [Design Manifesto](docs/MANIFESTO.md).

---

## Terminology

- `client`: Any UI surface (tablet, browser, simpit display) running the MFD experience. Clients talk to the local host over SignalR via `@codepic/mfd-core`.
- `host`: The local runtime that ships in this repository under `server/`. It runs alongside the game on the same machine, manages providers/executors, and brokers telemetry between clients and the game rig.
- `relay`: A future, remote service that bridges traffic between multiple hosts (for example, an organization-wide relay). It relies on namespace governance/verification but is **not** implemented in this codebase yet.

When extending documentation, reference these terms explicitly to avoid conflating the local host with any shared org infrastructure.

---

## Architecture Overview

The architecture is modular and extensible, supporting a wide range of frontend frameworks and deployment scenarios. Key components include:

- **Client Layer:**
  - Framework-agnostic UI built with React, Web Components, or other stacks.
  - Real-time telemetry and control panels for in-game systems.
  - [Client Architecture Documentation](docs/client.md)
  - [UI Layer Design](docs/ui-layer-design.md)
  - [Presentation Layer Design](docs/presentation-layer-design.md)

- **Core Communication:**
  - Uses SignalR for low-latency, bi-directional messaging.
  - All messages are validated against strict vocabularies (JSON schemas).
  - [Communication Architecture](docs/communication.md)
  - [Vocabulary System](docs/vocabularies.md)
  - [Vocabulary Conventions](docs/VocabularyConventions.md)

- **Extensibility:**
  - Pluggable providers and UI panels.
  - Theming via CSS tokens and manufacturer presets.
  - [Extensibility Guide](docs/Extensibility.md)

- **Server Layer:**
  - Lightweight .NET backend for message routing, command execution, and telemetry streaming.
  - Modular Command Executors and Data Providers.
  - [Server Architecture](docs/server.md)
  - [CommandExecutor Pattern](docs/CommndExecutorPattern.md)
  - [Event Flow Example](docs/EventFlow.md)
  - [Lifecycle Management](docs/Lifecycle.md)
  - [MessageBus Design](docs/MessageBus.md)

- **Testing & Quality:**
  - Schema validation, unit/integration tests, and end-to-end message flow checks.
  - [Testing Strategy](docs/TestingStrategy.md)

---

## Quick Links to Design Documents

- [Client Architecture](docs/client.md)
- [UI Layer Design](docs/ui-layer-design.md)
- [Presentation Layer Design](docs/presentation-layer-design.md)
- [Communication Architecture](docs/communication.md)
- [Vocabulary System](docs/vocabularies.md)
- [Vocabulary Conventions](docs/VocabularyConventions.md)
- [Extensibility Guide](docs/Extensibility.md)
- [Server Architecture](docs/server.md)
- [CommandExecutor Pattern](docs/CommndExecutorPattern.md)
- [Event Flow Example](docs/EventFlow.md)
- [Lifecycle Management](docs/Lifecycle.md)
- [MessageBus Design](docs/MessageBus.md)
- [Testing Strategy](docs/TestingStrategy.md)
- [Design Manifesto](docs/MANIFESTO.md)

---

For more details on any aspect, please refer to the linked documents above. Contributions and extensions are encouraged—see the [Extensibility Guide](docs/Extensibility.md) for how to get started.