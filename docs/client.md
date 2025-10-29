# Client Architecture Documentation

## Overview

The **Codepic MFD Client** is a framework-agnostic user interface layer designed to serve as the physical or virtual Multi-Function Display (MFD) for Star Citizen. It presents real-time in-game telemetry, control interfaces, and interactive panels across a wide range of device types—from mobile tablets and simpits to browser-based dashboards.

Clients always pair with a **local host** running on the game rig. The host exposes the SignalR endpoint, providers, and command executors described in `server/`. Any future relay (for example, an organization-wide bridge) will sit upstream of the host but is not part of this repository.

This document outlines the client’s architecture, responsibilities, and extensibility strategy as it evolves from a proof-of-concept into a scalable, multi-user interface platform.

---

## Key Responsibilities

- **Render game-relevant telemetry and controls** for various in-game systems (e.g. shields, power, navigation)  
- **Establish and maintain real-time bi-directional communication** with the local host via SignalR  
- **Provide a flexible and extensible UI development experience** across popular frontend frameworks like React, Angular, or Vanilla JS  

---

## Architecture Overview

```mermaid
graph TD
  A[Devices<br>(Tablet, PC, Simpit)]
  A --> B[Codepic MFD Client<br>(Browser App / UI Layer)]

  B --> C[@codepic/mfd-core<br>SignalR + Schemas + Providers]
  B --> D[UI Integration Layer<br>(React / Angular / Web Components)]
  B --> E[MFD UI Panels<br>Shields, Nav, Power, etc.]
```

## Package Responsibilities

### 1. `@codepic/mfd-core`

- Shared SignalR connection logic  
- Telemetry schemas and message definitions  
- Provider registry for custom data/control sources  
- Event bus for client communication  

### 2. `@codepic/mfd-ui-react`

- React SDK with `useMfdData()` hooks  
- Optional `<MfdProvider>` wrapper for context-based composition  
- Ready-made components (`<ShieldsPanel />`, `<NavPanel />`)  

### 3. `@codepic/mfd-ui`

- Framework-agnostic UI components built with Stencil  
- Exposes `<mfd-data>`, `<mfd-shields>`, etc.  
- Compatible with HTML, Astro, Svelte, or any non-React stack  

---

## Data Flow

1. **SignalR Stream Ingestion**  
   `@codepic/mfd-core` connects to the co-located host and subscribes to telemetry feeds.

2. **Provider Binding**  
   Each telemetry/control stream is abstracted through a provider registry:

   ```ts
   registerProvider('shields', myShieldsProvider);
   registerProvider('location', myNavigationProvider);
   ```

3. **UI Reactivity**  
   SDKs or Web Components render panels that reactively bind to updates, emit commands, or dispatch feedback.

---

## Deployment & Hosting

- **Deployment**: Static export (Next.js or Vite), optionally bundled as Electron or PWA  
- **Hosting options**:  
  - Local device (tablet/PC on LAN)  
  - Cloud-hosted (for persistent org displays)  
  - Embedded into simpits or DIY cockpits  

---

## Extensibility

- **Theming**: CSS token-based skinning with manufacturer presets (e.g. RSI, Drake)  
- **Pluggable Panels**: Dynamically register or replace UI modules by ID  
- **Composability**: Declarative layout builder (future) for dashboard authoring  
- **Provider Strategy**: External modules can inject alternate data/control handlers with no core changes  

---

## Development Workflow

1. Clone the monorepo and install dependencies  
2. Run telemetry simulator with `@codepic/mfd-mock-data`  
3. Use `@codepic/mfd-ui-react` or `@codepic/mfd-ui` to begin composing UIs  
4. Test and simulate interactions via hot-reload preview apps  

---

## Design Documents

- [UI Layer Design Document](./ui-layer-design.md)
- [Presentation Layer Design](./presentation-layer-design.md)
- [Provider Plugin System](./provider-architecture.md) _(TBD)_  
- [Developer Quickstart](./dev-setup.md) _(WIP)_  

---

## Design Areas to Deep Dive

This section outlines topics in the client architecture and presentation system that have been identified for further design and implementation work.

### 1. Component Composition Design
- Naming conventions for reusable panels, meters, indicators
- Slot patterns or prop schemas for MFD widgets
- Separation of structure vs. data-binding vs. presentation styling

### 2. Layout Composition and Responsive Grid System
- MFD-style layouts (e.g. 2x2 cockpits, stackable columns)
- Tailwind grid/flex patterns or custom layout primitives
- Anchoring, docking, and snapping behavior for dynamic UIs

### 3. Design Token Strategy (Shared Themes)
- Token definitions, source formats (JSON, CSS vars, Tailwind theme)
- Runtime theme switching or override layering
- Standardization across packages (`@codepic/mfd-theme`, etc.)

### 4. Design Language Spec (Styling Vocabulary)
- Canonical list of `mfd-` classes and utility aliases
- Visual spec for designers (Figma or visual docs)
- Class purpose, examples, and visual outcomes

### 5. Accessibility (A11y)
- Keyboard navigation patterns
- Color contrast validation across manufacturer themes
- ARIA attribute strategy for screen readers and live telemetry

### 6. Distribution and Bundling
- Tailwind pipeline for generating compiled styles
- CDN-ready CSS bundle
- Optional integration into host Tailwind configs (via `presets` or `content` scanning)
