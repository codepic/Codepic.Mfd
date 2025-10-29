# 📘 UI Layer Design Document  
**Project**: Codepic Star Citizen MFD  
**Module**: UI Architecture  
**Author**: Copilot (drafted for Jani)  
**Last Updated**: June 30, 2025

---

## 1. Overview

This document outlines the architecture, responsibilities, and extensibility strategy of the **UI layer** for the Codepic Star Citizen MFD platform. The goal is to provide a developer-agnostic user interface foundation that is reactive, modular, framework-adaptable, and capable of supporting cockpit-grade real-time feedback and interactivity.

---

## 2. Design Goals

- **Pluggability**: Allow developers to integrate the UI layer into React, Angular, static websites, or any modern frontend framework.
- **Ease of Use**: Provide pre-built components and DX-focused tooling (hooks, wrappers) that require minimal setup.
- **Abstraction**: Encapsulate real-time communication (e.g., SignalR) within a shared layer or inside UI elements.
- **Extendability**: Enable orgs to override core components, create theme variants, and swap telemetry/control providers.
- **Portability**: Support responsive layouts for desktop, tablet, and physical MFD builds.

---

## 3. UI Layer Packaging Strategy

### 📦 Shared Core (always required)

- **Package**: `@codepic/mfd-core`
- **Purpose**: Provides telemetry/event schema, SignalR client, connection lifecycle management, and provider registry.

### 🌿 Framework-Specific SDKs

| Package                   | Target Framework     |
|---------------------------|----------------------|
| `@codepic/mfd-ui-react`   | React / Next.js      |
| `@codepic/mfd-ui-angular` | Angular (future)     |
| `@codepic/mfd-ui`         | Web Components (Stencil) |
| `@codepic/mfd-ui-devkit`  | Shared CSS / Icons (optional) |

---

## 4. React SDK (`@codepic/mfd-ui-react`)

### Provided APIs

- `useMfdData(type?: string)` – Connects to `@codepic/mfd-core` and returns real-time data via React hook.
- `MfdProvider` – Optional context wrapper to scope MFD data or layouts.
- Pre-built components:
  - `<ShieldsPanel />`
  - `<NavPanel />`
  - `<StatusBar />`
- Theme tokens, CSS modules or Tailwind variant export.

### Example Usage

```tsx
import { useMfdData } from '@codepic/mfd-ui-react';

export default function Location() {
  const { data } = useMfdData('location');
  return <div>Zone: {data?.zone ?? 'Unknown'}</div>;
}
```

## 5. Web Component SDK (`@codepic/mfd-ui`)

### Framework-Agnostic Implementation via Stencil

- Components: `<mfd-shields>`, `<mfd-location>`, `<mfd-data />`, etc.
- Automatically initializes SignalR via `@codepic/mfd-core`
- Emits custom events (e.g., `locationUpdate`, `shieldsUpdate`) and reflects values via attributes/props
- Supports usage in static sites, CMS environments, and any frontend stack

### Example Usage

```html
<!-- CDN import -->
<script type="module" src="https://cdn.skypack.dev/@codepic/mfd-ui"></script>

<mfd-location></mfd-location>
```

## 6. Extensibility Model

### 🔌 Providers

The UI layer supports a pluggable provider architecture, allowing developers to inject or override subsystems such as telemetry sources, control mappings, or display logic.

```ts
registerProvider('shields', customShieldsProvider);
registerProvider('location', experimentalNavStream);
```

This enables:

- Runtime override of data/control logic  
- Org-specific custom behavior  
- Mock data injection for testing and simulation  
- Multi-source telemetry fusion (e.g., combining game APIs and external sensors)  

---

## 7. Theming

### Strategy

- Token-based theming using CSS variables or a theme registry  
- Manufacturer-inspired presets (e.g., RSI, Anvil, Drake)  
- Dark mode and colorblind-accessible variants  

### Overrides

- **React**: via Tailwind config or styled-components  
- **Web Components**: via CSS custom properties or `part` attributes  
- **External JSON themes** (future): for user-defined skinning of MFD dashboards  

---

## 8. Accessibility & Responsiveness

### Touch Optimization

- Interactive elements ≥ 44×44px for tap-friendly design  
- Animations and pressed states for visual feedback  

### Layout Responsiveness

- Fluid grid layouts that scale from smartphone to desktop  
- Snap-point breakpoints for MFD-style grid templating  

### A11y Considerations

- ARIA roles/labels built into all core UI components  
- Keyboard navigation and spatial focus support  
- Live region indicators for dynamic telemetry  

---

## 9. Testing & Simulation

- **@codepic/mfd-mock-data**:
  - Randomized or script-driven telemetry generators  
  - Simulated game state transitions for UI validation  
  - Headless test runner for CI environments  

- **React Storybook** (React-only):
  - Isolated component previews and theme testing  

- **Web Component demo shell**:  
  - Standalone showcase for public or CDN-embedded users  

---

## 10. Future Expansion

### 🧩 Drag-and-Drop UI Composer

- In-browser visual editor for dashboard layout  
- Stores JSON-based layout/config/profile  
- Enables org-wide MFD templates  

### 🗣️ Voice UI (Experimental)

- Optional provider that listens for voice commands  
- Mapped to telemetry/control commands via plugin registry  

### 📁 Profile-Based Layouts

```json
{
  "id": "reclaimer_engineering_deck",
  "theme": "drake",
  "layout": "2x2-grid",
  "panels": ["shields", "oreBay", "cooling", "systemStatus"]
}
```

---

## 11. Appendix

### React SDK Install

```bash
npm install @codepic/mfd-core @codepic/mfd-ui-react
```

### Example `next.config.js`

```js
// next.config.js
module.exports = {
  transpilePackages: ['@codepic/mfd-ui-react']
};
```

---

## 🎯 Summary

This design enables:

- **Framework-native integration** for React/Angular/static websites  
- **Pluggable architecture** with easily swappable providers  
- **Rich visual and functional customization** via theming and telemetry  
- A stable, scalable UI platform that can evolve with your org—and beyond  
