# Vocabulary System Design

## 📜 Background

In the MFD platform, **vocabularies** define the semantic meaning of messages. They represent structured, publishable sets of message types—each tied to a namespace and a validating schema. Rather than hardcoding intent, the platform relies on vocabularies to describe what commands mean, how data should be shaped, and which interactions are available.

This enables **open extensibility**: contributors can publish new vocabularies to support games, protocols, roles, UI patterns, or workflows—all without modifying the platform itself.

## 🎯 Purpose

- Define shared **language contracts** for communication between clients, servers, and extensions
- Enable discoverability of message types and their parameters
- Allow contributors to create feature packs (commands, telemetry, config) without touching core logic
- Support schema-based validation for safety and tooling

## 🧩 Vocabulary Structure

A vocabulary is composed of:

- **Namespace**: Unique hierarchical identifier, e.g. `sc.command.jump`
- **Schema**: A JSON Schema URI that defines the structure of each message
- **Label**: Human-readable name or intent (e.g. `"Jump Command"`)
- **Version**: Optional version tag to track compatibility
- **Description**: Explanation of what the message represents

Example Vocabulary Entry:

```json
{
  "namespace": "sc.command.jump",
  "schema": "https://schemas.codepic.io/sc/command/jump.json",
  "label": "Jump Command",
  "version": "1.0.0",
  "description": "Triggers quantum jump in Star Citizen if cooldown allows."
}
```

## 📦 Vocabulary Packs

Vocabulary entries are grouped into **Vocabulary Packs**, which may be published as:

- Standalone JSON manifests
- NuGet packages or NPM modules
- Git repositories

Each pack may include:

- Multiple message definitions
- Associated schemas
- Documentation for integration

These packs are meant to be referenced by **Command Executors**, **Data Providers**, or **Client Panels**, declaring what they support and how they behave.

## 🧠 Usage in the Platform

- **Clients**: Use vocabularies to validate interactions and render dynamic UIs
- **Servers**: Route messages by namespace, validate payloads, and map commands to executors
- **Extensions**: Declare support for vocabularies to enable new capabilities

## 🔍 Discoverability

In the future, the platform may offer:

- A **Vocabulary Registry** for browsing published packs
- **Live schema validation** tools
- **UI bindings** to show what actions are available and how they map to the runtime

## 🚧 Guidelines for Authors

- Use globally unique namespaces (reverse domain pattern recommended)
- Publish schemas alongside the vocabulary manifest
- Version your vocabularies clearly
- Avoid side effects or implicit behavior in vocabulary metadata
- Treat vocabularies as declarative—not executable

## 🛠️ Future Considerations

- Vocabulary dependency resolution (e.g. `sc.command.mining` depends on `sc.telemetry.rock_cluster`)
- Validator tooling for pack authors
- Runtime introspection APIs for dynamic UI and executor configuration
- Mapping vocabularies to role-based access control or org permissions

